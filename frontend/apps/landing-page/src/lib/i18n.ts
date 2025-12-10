'use client';

import { useTranslations as useNextIntlTranslations, useLocale as useNextIntlLocale } from 'next-intl';

export function useTranslations(namespace?: string) {
  return useNextIntlTranslations(namespace);
}

export function useLocale() {
  return useNextIntlLocale();
}

export function useIsRTL() {
  const locale = useLocale();
  return locale === 'ar';
}
