'use client';

import { useTranslations as useNextIntlTranslations } from 'next-intl';

export function useTranslations(namespace?: string) {
  return useNextIntlTranslations(namespace);
}

export function useLocale() {
  if (typeof window === 'undefined') return 'en';
  return document.cookie.split('; ').find(row => row.startsWith('NEXT_LOCALE='))?.split('=')[1] || 'en';
}

export function isRTL() {
  return useLocale() === 'ar';
}
