
import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { Inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';

interface User {
  userId: number;
  firstName: string;
  lastName: string;
  email: string;
  roleName: string;
  isActive: boolean;
  createdAt: string;
}

interface LoginResponse {
  message: string;
  token: string;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {

  private readonly apiUrl = 'http://localhost:5183/api';

  email = '';
  password = '';
  search = '';

  token = signal<string | null>(null);
  roleId = signal<number | null>(null);
  users = signal<User[]>([]);
  loading = signal(false);
  error = signal('');
  totalCount = signal(0);
  newUser = {
      firstName: '',
      lastName: '',
      email: '',
      password: '',
      roleId: 3
   };

  showCreateForm = signal(false);
  successMessage = signal('');
  editingUserId = signal<number | null>(null);

  editUser = {
    firstName: '',
    lastName: '',
    email: '',
    roleId: 3
  };

  constructor(
    private http: HttpClient,
    @Inject(PLATFORM_ID) private platformId: object
  ) {}

  ngOnInit(): void {
    if (isPlatformBrowser(this.platformId)) {
      const savedToken = sessionStorage.getItem('authToken');

      if (savedToken) {
        this.token.set(savedToken);
        this.setRoleFromToken(savedToken);
        this.loadUsers();
      }
    }
  }

  login(): void {
    this.error.set('');

    if (!this.email || !this.password) {
      this.error.set('Ingresa tu correo y contraseña.');
      return;
    }

    this.loading.set(true);

    this.http.post<LoginResponse>(
      `${this.apiUrl}/Auth/login`,
      {
        email: this.email,
        password: this.password
      }
    ).subscribe({
      next: (response) => {
        sessionStorage.setItem('authToken', response.token);
        this.token.set(response.token);
        this.setRoleFromToken(response.token);
        this.password = '';
        this.loading.set(false);
        this.loadUsers();
      },
      error: (err) => {
        this.loading.set(false);

        if (err.status === 401) {
          this.error.set('Correo o contraseña incorrectos.');
        } else if (err.status === 429) {
          this.error.set('Demasiados intentos. Espera un minuto e inténtalo nuevamente.');
        } else if (err.status === 0) {
          this.error.set('No se pudo conectar con el servidor.');
        } else {
          this.error.set('Ocurrió un error al iniciar sesión.');
        }
      }
    });
  }

  loadUsers(): void {
    const currentToken = this.token();

    if (!currentToken) return;

    this.loading.set(true);

    const headers = new HttpHeaders({
      Authorization: `Bearer ${currentToken}`
    });

    const params = new HttpParams()
      .set('page', '1')
      .set('pageSize', '100')
      .set('search', this.search);

    this.http.get<any>(
      `${this.apiUrl}/Users`,
      { headers, params }
    ).subscribe({
      next: (response) => {
        this.users.set(response.items ?? []);
        this.totalCount.set(response.totalCount ?? 0);
        this.loading.set(false);
      },
      error: (err) => {
        this.loading.set(false);

        if (err.status === 401) {
          this.logout();
          this.error.set('Tu sesión expiró. Inicia sesión nuevamente.');
        } else {
          this.error.set('No se pudieron cargar los usuarios.');
        }
      }
    });
  }

  logout(): void {
    sessionStorage.removeItem('authToken');
    this.token.set(null);
    this.users.set([]);
    this.email = '';
    this.password = '';
    this.search = '';
    this.error.set('');
    this.successMessage.set('');
    this.showCreateForm.set(false);
    this.roleId.set(null);
  }

  createUser(): void {
    this.error.set('');
    this.successMessage.set('');

    const currentToken = this.token();

    if (!currentToken) return;

    if (
        !this.newUser.firstName.trim() ||
        !this.newUser.lastName.trim() ||
        !this.newUser.email.trim() ||
        !this.newUser.password
      ) {
        this.error.set('Completa todos los campos.');
        return;
      }

    const headers = new HttpHeaders({
      Authorization: `Bearer ${currentToken}`
    });

    this.loading.set(true);

    this.http.post(
      `${this.apiUrl}/Users`,
      this.newUser,
      { headers }
    ).subscribe({
      next: () => {
        this.loading.set(false);
        this.showCreateForm.set(false);

        this.successMessage.set('Usuario creado correctamente.');

        this.newUser = {
          firstName: '',
          lastName: '',
          email: '',
          password: '',
          roleId: 3
        };

        this.loadUsers();
      },
      error: (err) => {
        this.loading.set(false);

        if (err.status === 403) {
          this.error.set('No tienes permisos para crear este usuario o asignar ese rol.');
        } else if (err.status === 400) {
          this.error.set(
            err.error?.message || 'Verifica los datos ingresados.'
          );
        } else if (err.status === 409) {
          this.error.set('El correo electrónico ya está registrado.');
        } else {
          this.error.set('No se pudo crear el usuario.');
        }
      }
    });
  }

  openEdit(user: User): void {
  this.error.set('');
  this.successMessage.set('');

  this.editingUserId.set(user.userId);

  this.editUser = {
    firstName: user.firstName,
    lastName: user.lastName,
    email: user.email,
    roleId: user.roleName === 'SuperAdmin'
      ? 1
      : user.roleName === 'Admin' ? 2 : 3
  };
}

updateUser(): void {
  const id = this.editingUserId();
  const currentToken = this.token();

  if (!id || !currentToken) return;

  this.error.set('');
  this.successMessage.set('');
  this.loading.set(true);

  const headers = new HttpHeaders({
    Authorization: `Bearer ${currentToken}`
  });

  this.http.put(
    `${this.apiUrl}/Users/${id}`,
    this.editUser,
    { headers }
  ).subscribe({
    next: () => {
      this.loading.set(false);
      this.editingUserId.set(null);
      this.successMessage.set('Usuario actualizado correctamente.');
      this.loadUsers();
    },
    error: (err) => {
      this.loading.set(false);

      if (err.status === 403) {
        this.error.set('No tienes permisos para modificar este usuario.');
      } else if (err.status === 400) {
        this.error.set(err.error?.message || 'Verifica los datos ingresados.');
      } else if (err.status === 404) {
        this.error.set('El usuario ya no existe.');
      } else {
        this.error.set('No se pudo actualizar el usuario.');
      }
    }
  });
}

deactivateUser(user: User): void {
  if (!confirm(`¿Deseas desactivar al usuario ${user.firstName} ${user.lastName}?`)) {
    return;
  }

  const currentToken = this.token();

  if (!currentToken) return;

  const headers = new HttpHeaders({
    Authorization: `Bearer ${currentToken}`
  });

  this.loading.set(true);
  this.error.set('');
  this.successMessage.set('');

  this.http.patch(
    `${this.apiUrl}/Users/${user.userId}/deactivate`,
    {},
    { headers }
  ).subscribe({
    next: () => {
      this.loading.set(false);
      this.successMessage.set('Usuario desactivado correctamente.');
      this.loadUsers();
    },
    error: (err) => {
      this.loading.set(false);

      if (err.status === 403) {
        this.error.set('No tienes permisos para desactivar este usuario.');
      } else if (err.status === 400) {
        this.error.set(err.error?.message || 'No se pudo desactivar el usuario.');
      } else if (err.status === 404) {
        this.error.set('El usuario no existe.');
      } else {
        this.error.set('Ocurrió un error al desactivar el usuario.');
      }
    }
  });
}

deleteUser(user: User): void {
  if (!confirm(`¿Estás seguro de eliminar al usuario ${user.firstName} ${user.lastName}? Esta acción realizará una eliminación lógica.`)) {
    return;
  }

  const currentToken = this.token();

  if (!currentToken) return;

  const headers = new HttpHeaders({
    Authorization: `Bearer ${currentToken}`
  });

  this.loading.set(true);
  this.error.set('');
  this.successMessage.set('');

  this.http.delete(
    `${this.apiUrl}/Users/${user.userId}`,
    { headers }
  ).subscribe({
    next: () => {
      this.loading.set(false);
      this.successMessage.set('Usuario eliminado correctamente.');
      this.loadUsers();
    },
    error: (err) => {
      this.loading.set(false);

      if (err.status === 403) {
        this.error.set('No tienes permisos para eliminar este usuario.');
      } else if (err.status === 400) {
        this.error.set(err.error?.message || 'No se pudo eliminar el usuario.');
      } else if (err.status === 404) {
        this.error.set('El usuario no existe.');
      } else {
        this.error.set('Ocurrió un error al eliminar el usuario.');
      }
    }
  });
}

private setRoleFromToken(token: string): void {
  try {
    const payload = JSON.parse(
      atob(token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/'))
    );

    this.roleId.set(Number(payload.role_id));
  } catch {
    this.roleId.set(null);
  }
}
}
