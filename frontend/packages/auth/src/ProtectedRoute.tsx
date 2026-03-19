'use client';

import React, { useEffect } from 'react';
import { useRouter, usePathname } from 'next/navigation';
import { useAuth } from './AuthContext';

// ========================================
// Types
// ========================================

interface ProtectedRouteProps {
  children: React.ReactNode;
  requiredRoles?: string[];
  fallbackUrl?: string;
  loadingComponent?: React.ReactNode;
}

// ========================================
// Protected Route Component
// ========================================

export function ProtectedRoute({ 
  children, 
  requiredRoles = [],
  fallbackUrl = '/login',
  loadingComponent 
}: ProtectedRouteProps) {
  const router = useRouter();
  const pathname = usePathname();
  const { isAuthenticated, isLoading, hasAnyRole, user } = useAuth();

  useEffect(() => {
    if (!isLoading) {
      if (!isAuthenticated) {
        // Redirect to login with return URL
        const returnUrl = encodeURIComponent(pathname);
        router.push(`${fallbackUrl}?returnUrl=${returnUrl}`);
      } else if (requiredRoles.length > 0 && !hasAnyRole(requiredRoles)) {
        // User doesn't have required role, redirect to unauthorized or dashboard
        router.push('/dashboard');
      }
    }
  }, [isAuthenticated, isLoading, hasAnyRole, requiredRoles, router, pathname, fallbackUrl]);

  if (isLoading) {
    return (
      <>
        {loadingComponent || (
          <div className="min-h-screen flex items-center justify-center">
            <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-green-600"></div>
          </div>
        )}
      </>
    );
  }

  if (!isAuthenticated) {
    return null;
  }

  if (requiredRoles.length > 0 && !hasAnyRole(requiredRoles)) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="text-center">
          <h1 className="text-2xl font-bold text-gray-800 mb-2">Unauthorized</h1>
          <p className="text-gray-600">You don&apos;t have permission to access this page.</p>
        </div>
      </div>
    );
  }

  return <>{children}</>;
}

// ========================================
// Public Only Route (redirects if authenticated)
// ========================================

interface PublicOnlyRouteProps {
  children: React.ReactNode;
  redirectUrl?: string;
}

export function PublicOnlyRoute({ 
  children, 
  redirectUrl = '/dashboard' 
}: PublicOnlyRouteProps) {
  const router = useRouter();
  const { isAuthenticated, isLoading } = useAuth();

  useEffect(() => {
    if (!isLoading && isAuthenticated) {
      router.push(redirectUrl);
    }
  }, [isAuthenticated, isLoading, router, redirectUrl]);

  if (isLoading) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-green-600"></div>
      </div>
    );
  }

  if (isAuthenticated) {
    return null;
  }

  return <>{children}</>;
}

// ========================================
// Role Based Components
// ========================================

interface RoleBasedProps {
  children: React.ReactNode;
  roles: string[];
  fallback?: React.ReactNode;
}

export function RoleBased({ children, roles, fallback = null }: RoleBasedProps) {
  const { hasAnyRole } = useAuth();
  
  if (!hasAnyRole(roles)) {
    return <>{fallback}</>;
  }
  
  return <>{children}</>;
}
