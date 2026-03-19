# NanoKids Auth Package

Authentication context and hooks for NanoKids applications.

## Installation

```bash
pnpm add @nanokids/auth
```

## Usage

### AuthProvider

Wrap your application with AuthProvider:

```tsx
import { AuthProvider } from '@nanokids/auth';

function App() {
  return (
    <AuthProvider
      authType="tenant" // or 'master'
      apiBaseUrl="http://localhost:5072"
      onLoginSuccess={(user, tokens) => console.log('Logged in:', user)}
      onLogout={() => console.log('Logged out')}
    >
      <YourApp />
    </AuthProvider>
  );
}
```

### useAuth Hook

```tsx
import { useAuth } from '@nanokids/auth';

function LoginPage() {
  const { user, isAuthenticated, isLoading, login, logout, hasRole } = useAuth();

  const handleLogin = async () => {
    await login('user@example.com', 'password');
  };

  if (isLoading) return <Loading />;
  
  if (!isAuthenticated) {
    return <button onClick={handleLogin}>Login</button>;
  }

  return (
    <div>
      <p>Welcome, {user.fullName}</p>
      {hasRole('Admin') && <AdminPanel />}
      <button onClick={logout}>Logout</button>
    </div>
  );
}
```

### ProtectedRoute

```tsx
import { ProtectedRoute } from '@nanokids/auth';

function Dashboard() {
  return (
    <ProtectedRoute requiredRoles={['Admin', 'Manager']}>
      <DashboardContent />
    </ProtectedRoute>
  );
}
```

## API Reference

### AuthContextType

- `user: User | null` - Current authenticated user
- `isAuthenticated: boolean` - Whether user is logged in
- `isLoading: boolean` - Auth initialization loading state
- `login(email, password): Promise<void>` - Login function
- `logout(): void` - Logout function
- `refreshToken(): Promise<boolean>` - Refresh access token
- `hasRole(role): boolean` - Check if user has specific role
- `hasAnyRole(roles): boolean` - Check if user has any of the roles

## License

MIT
