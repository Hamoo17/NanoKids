// ========================================
// Auth Configuration
// ========================================

import { AuthConfig } from './types';

export const MASTER_AUTH_CONFIG: AuthConfig = {
  tokenKey: 'token',
  refreshTokenKey: 'refreshToken',
  userKey: 'user',
  tokenExpiryKey: 'tokenExpiry',
};

export const TENANT_AUTH_CONFIG: AuthConfig = {
  tokenKey: 'tenant_token',
  refreshTokenKey: 'tenant_refreshToken',
  userKey: 'tenant_user',
  tokenExpiryKey: 'tenant_tokenExpiry',
};

export const getAuthConfig = (authType: 'master' | 'tenant'): AuthConfig => {
  return authType === 'master' ? MASTER_AUTH_CONFIG : TENANT_AUTH_CONFIG;
};
