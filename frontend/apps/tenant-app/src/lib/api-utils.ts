/**
 * Extracts tenant ID from subdomain and builds the backend API URL
 * Example: demo.nanokids.com -> demo.api.nanokids.com
 * Local dev: demo.localhost -> localhost:5072 (with tenant ID extracted separately)
 */
export function getApiBaseUrl(): string {
  if (typeof window === 'undefined') {
    // Server-side: use environment variable
    return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
  }

  const hostname = window.location.hostname;
  
  // Pure localhost (no subdomain) - use env variable
  if (hostname === 'localhost' || hostname === '127.0.0.1') {
    return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
  }

  // Extract subdomain (tenant ID)
  const parts = hostname.split('.');
  
  // Handle local development with subdomain: demo.localhost
  if (parts.length === 2 && parts[1] === 'localhost') {
    // Use localhost API but tenant ID is available from subdomain
    return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
  }
  
  // Production: Need at least 3 parts: [tenant, domain, tld] e.g., demo.nanokids.com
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
 * Local dev: demo.localhost -> demo
 */
export function getTenantIdFromSubdomain(): string | null {
  if (typeof window === 'undefined') {
    return null;
  }

  const hostname = window.location.hostname;
  
  // Pure localhost (no subdomain) - no tenant ID
  if (hostname === 'localhost' || hostname === '127.0.0.1') {
    return null;
  }

  const parts = hostname.split('.');
  
  // Handle local development with subdomain: demo.localhost
  if (parts.length === 2 && parts[1] === 'localhost') {
    return parts[0]; // Extract tenant ID from subdomain
  }
  
  // Production: Need at least 3 parts for tenant subdomain
  if (parts.length < 3) {
    return null;
  }

  return parts[0];
}
