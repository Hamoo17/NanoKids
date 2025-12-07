/**
 * Extracts tenant ID from subdomain and builds the backend API URL
 * Example: demo.nanokids.com -> demo.api.nanokids.com
 */
export function getApiBaseUrl(): string {
  if (typeof window === 'undefined') {
    // Server-side: use environment variable
    return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
  }

  const hostname = window.location.hostname;
  
  // Development/localhost - use env variable
  if (hostname === 'localhost' || hostname === '127.0.0.1') {
    return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
  }

  // Extract subdomain (tenant ID)
  const parts = hostname.split('.');
  
  // Need at least 3 parts: [tenant, domain, tld] e.g., demo.nanokids.com
  if (parts.length < 3) {
    console.warn('Unable to extract tenant from hostname:', hostname);
    return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
  }

  const tenantId = parts[0];
  const domain = parts.slice(1).join('.'); // nanokids.com
  
  // Build API URL: tenant.api.domain.com
  return `https://${tenantId}.api.${domain}`;
}

/**
 * Extracts tenant ID from subdomain
 * Example: demo.nanokids.com -> demo
 */
export function getTenantIdFromSubdomain(): string | null {
  if (typeof window === 'undefined') {
    return null;
  }

  const hostname = window.location.hostname;
  
  // Development/localhost - no subdomain tenant
  if (hostname === 'localhost' || hostname === '127.0.0.1') {
    return null;
  }

  const parts = hostname.split('.');
  
  // Need at least 3 parts for tenant subdomain
  if (parts.length < 3) {
    return null;
  }

  return parts[0];
}
