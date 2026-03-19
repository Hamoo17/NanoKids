'use client';
import { jsx as _jsx, Fragment as _Fragment, jsxs as _jsxs } from "react/jsx-runtime";
import { useEffect } from 'react';
import { useRouter, usePathname } from 'next/navigation';
import { useAuth } from './AuthContext';
export function ProtectedRoute({ children, requiredRoles = [], fallbackUrl = '/login', loadingComponent }) {
    const router = useRouter();
    const pathname = usePathname();
    const { isAuthenticated, isLoading, hasAnyRole, user } = useAuth();
    useEffect(() => {
        if (!isLoading) {
            if (!isAuthenticated) {
                const returnUrl = encodeURIComponent(pathname);
                router.push(`${fallbackUrl}?returnUrl=${returnUrl}`);
            }
            else if (requiredRoles.length > 0 && !hasAnyRole(requiredRoles)) {
                router.push('/dashboard');
            }
        }
    }, [isAuthenticated, isLoading, hasAnyRole, requiredRoles, router, pathname, fallbackUrl]);
    if (isLoading) {
        return (_jsx(_Fragment, { children: loadingComponent || (_jsx("div", { className: "min-h-screen flex items-center justify-center", children: _jsx("div", { className: "animate-spin rounded-full h-12 w-12 border-b-2 border-green-600" }) })) }));
    }
    if (!isAuthenticated) {
        return null;
    }
    if (requiredRoles.length > 0 && !hasAnyRole(requiredRoles)) {
        return (_jsx("div", { className: "min-h-screen flex items-center justify-center", children: _jsxs("div", { className: "text-center", children: [_jsx("h1", { className: "text-2xl font-bold text-gray-800 mb-2", children: "Unauthorized" }), _jsx("p", { className: "text-gray-600", children: "You don't have permission to access this page." })] }) }));
    }
    return _jsx(_Fragment, { children: children });
}
export function PublicOnlyRoute({ children, redirectUrl = '/dashboard' }) {
    const router = useRouter();
    const { isAuthenticated, isLoading } = useAuth();
    useEffect(() => {
        if (!isLoading && isAuthenticated) {
            router.push(redirectUrl);
        }
    }, [isAuthenticated, isLoading, router, redirectUrl]);
    if (isLoading) {
        return (_jsx("div", { className: "min-h-screen flex items-center justify-center", children: _jsx("div", { className: "animate-spin rounded-full h-12 w-12 border-b-2 border-green-600" }) }));
    }
    if (isAuthenticated) {
        return null;
    }
    return _jsx(_Fragment, { children: children });
}
export function RoleBased({ children, roles, fallback = null }) {
    const { hasAnyRole } = useAuth();
    if (!hasAnyRole(roles)) {
        return _jsx(_Fragment, { children: fallback });
    }
    return _jsx(_Fragment, { children: children });
}
