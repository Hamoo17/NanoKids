import { createApiClient } from '@nanokids/api-client';

const API_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';

export const api = createApiClient({
  baseURL: API_URL,
});

// Helper to fetch landing page content
export async function getLandingContent() {
  try {
    const response = await fetch(`${API_URL}/api/landing`, {
      next: { revalidate: 3600 }, // Revalidate every hour
    });
    
    if (!response.ok) {
      console.error('Failed to fetch landing content:', response.status);
      return null;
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
      next: { revalidate: 3600 }, // Revalidate every hour
    });
    
    if (!response.ok) {
      console.error('Failed to fetch plans:', response.status);
      return [];
    }
    
    const result = await response.json();
    return result.data || [];
  } catch (error) {
    console.error('Error fetching plans:', error);
    return [];
  }
}
