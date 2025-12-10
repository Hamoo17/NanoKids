'use client';

import { NextIntlClientProvider } from 'next-intl';
import { useEffect, useState } from 'react';

// Import both message files statically to avoid dynamic import issues with static export
import enMessages from '../../messages/en.json';
import arMessages from '../../messages/ar.json';

const messagesMap: Record<string, any> = {
  en: enMessages,
  ar: arMessages,
};

export default function LocaleProvider({ children }: { children: React.ReactNode }) {
  const [locale, setLocale] = useState('en');
  const [isClient, setIsClient] = useState(false);

  useEffect(() => {
    setIsClient(true);
    
    // Get locale from localStorage or default to 'en'
    const savedLocale = localStorage.getItem('NEXT_LOCALE') || 'en';
    setLocale(savedLocale);

    // Set HTML attributes
    document.documentElement.dir = savedLocale === 'ar' ? 'rtl' : 'ltr';
    document.documentElement.lang = savedLocale;
  }, []);

  // Always render with the provider to avoid hydration mismatch
  const messages = messagesMap[locale] || messagesMap.en;

  return (
    <NextIntlClientProvider locale={locale} messages={messages}>
      {children}
    </NextIntlClientProvider>
  );
}
