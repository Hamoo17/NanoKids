import { createApiClient } from '@nanokids/api-client';

const API_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';

export const api = createApiClient({
  baseURL: API_URL,
});

// Helper to fetch landing page content
export async function getLandingContent() {
  try {
    const response = await fetch(`${API_URL}/api/landing`, {
      cache: 'no-store', // Always fetch fresh data for landing page
    });
    
    if (!response.ok) {
      throw new Error('Failed to fetch landing content');
    }
    
    const result = await response.json();
    return result.data;
  } catch (error) {
    console.error('Error fetching landing content:', error);
    return null;
  }
}

export async function getPlans() {
  try {
    const response = await fetch(`${API_URL}/api/plans`, {
      cache: 'no-store',
    });
    
    if (!response.ok) {
      throw new Error('Failed to fetch plans');
    }
    
    const result = await response.json();
    return result.data || [];
  } catch (error) {
    console.error('Error fetching plans:', error);
    return [];
  }
}
