import type { AuthContextType, AuthProviderProps } from './types';
export declare function AuthProvider({ children, authType, apiBaseUrl, onLoginSuccess, onLogout }: AuthProviderProps): import("react/jsx-runtime").JSX.Element;
export declare function useAuth(): AuthContextType;
export declare function useAuthToken(): string | null;
export declare function useIsAuthenticated(): boolean;
//# sourceMappingURL=AuthContext.d.ts.map