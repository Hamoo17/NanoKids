import React from 'react';
interface ProtectedRouteProps {
    children: React.ReactNode;
    requiredRoles?: string[];
    fallbackUrl?: string;
    loadingComponent?: React.ReactNode;
}
export declare function ProtectedRoute({ children, requiredRoles, fallbackUrl, loadingComponent }: ProtectedRouteProps): import("react/jsx-runtime").JSX.Element | null;
interface PublicOnlyRouteProps {
    children: React.ReactNode;
    redirectUrl?: string;
}
export declare function PublicOnlyRoute({ children, redirectUrl }: PublicOnlyRouteProps): import("react/jsx-runtime").JSX.Element | null;
interface RoleBasedProps {
    children: React.ReactNode;
    roles: string[];
    fallback?: React.ReactNode;
}
export declare function RoleBased({ children, roles, fallback }: RoleBasedProps): import("react/jsx-runtime").JSX.Element;
export {};
//# sourceMappingURL=ProtectedRoute.d.ts.map