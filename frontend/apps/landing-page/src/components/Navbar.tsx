'use client';

import { useState, useEffect } from 'react';
import Link from 'next/link';
import Image from 'next/image';
import { Menu, X } from 'lucide-react';
import { useTranslations } from 'next-intl';
import LanguageSwitcher from './LanguageSwitcher';

export function Navbar() {
  const [isOpen, setIsOpen] = useState(false);
  const [isRtl, setIsRtl] = useState(false);
  const t = useTranslations('nav');

  useEffect(() => {
    // Check initial RTL state
    setIsRtl(document.documentElement.dir === 'rtl');

    // Watch for dir changes
    const observer = new MutationObserver((mutations) => {
      mutations.forEach((mutation) => {
        if (mutation.attributeName === 'dir') {
          setIsRtl(document.documentElement.dir === 'rtl');
        }
      });
    });

    observer.observe(document.documentElement, { attributes: true });
    return () => observer.disconnect();
  }, []);

  return (
    <nav className="fixed top-0 left-0 right-0 z-50 bg-white/95 backdrop-blur-sm border-b border-gray-200">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex justify-between items-center h-16 sm:h-20">
          {/* Logo */}
          <Link href="/" className={`flex items-center ${isRtl ? 'gap-2 flex-row-reverse' : 'gap-2'}`}>
            <Image 
              src="/Logo_Icon_Only.png" 
              alt="NanoKids Icon" 
              width={40} 
              height={40} 
              className="w-10 h-10"
            />
            <Image 
              src="/Logo_Text_Only.png" 
              alt="NanoKids" 
              width={120} 
              height={32} 
              className="h-8 w-auto hidden sm:block"
            />
          </Link>

          {/* Desktop Navigation */}
          <div className={`hidden md:flex items-center ${isRtl ? 'gap-8 flex-row-reverse' : 'gap-8'}`}>
            <Link href="#features" className="text-gray-600 hover:text-blue-400 font-medium transition-colors">
              {t('features')}
            </Link>
            <Link href="#pricing" className="text-gray-600 hover:text-blue-400 font-medium transition-colors">
              {t('pricing')}
            </Link>
            <Link href="#testimonials" className="text-gray-600 hover:text-blue-400 font-medium transition-colors">
              {t('testimonials')}
            </Link>
            <Link href="#faq" className="text-gray-600 hover:text-blue-400 font-medium transition-colors">
              {t('faq')}
            </Link>
            <Link href="/login" className="text-gray-600 hover:text-blue-400 font-medium transition-colors">
              {t('login')}
            </Link>
            <LanguageSwitcher />
            <Link href="/signup" className="btn-primary">
              {t('getStarted')}
            </Link>
          </div>

          {/* Mobile Menu Button */}
          <button
            onClick={() => setIsOpen(!isOpen)}
            className="md:hidden p-2 rounded-lg hover:bg-gray-100 transition-colors"
          >
            {isOpen ? <X className="w-6 h-6" /> : <Menu className="w-6 h-6" />}
          </button>
        </div>
      </div>

      {/* Mobile Menu */}
      {isOpen && (
        <div className="md:hidden bg-white border-t border-gray-200">
          <div className={`px-4 py-6 space-y-4 ${isRtl ? 'text-right' : 'text-left'}`}>
            <Link href="#features" className="block text-gray-600 hover:text-blue-400 font-medium" onClick={() => setIsOpen(false)}>
              {t('features')}
            </Link>
            <Link href="#pricing" className="block text-gray-600 hover:text-blue-400 font-medium" onClick={() => setIsOpen(false)}>
              {t('pricing')}
            </Link>
            <Link href="#testimonials" className="block text-gray-600 hover:text-blue-400 font-medium" onClick={() => setIsOpen(false)}>
              {t('testimonials')}
            </Link>
            <Link href="#faq" className="block text-gray-600 hover:text-blue-400 font-medium" onClick={() => setIsOpen(false)}>
              {t('faq')}
            </Link>
            <Link href="/login" className="block text-gray-600 hover:text-blue-400 font-medium" onClick={() => setIsOpen(false)}>
              {t('login')}
            </Link>
            <div className="pt-2">
              <LanguageSwitcher />
            </div>
            <Link href="/signup" className="btn-primary block text-center" onClick={() => setIsOpen(false)}>
              {t('getStarted')}
            </Link>
          </div>
        </div>
      )}
    </nav>
  );
}
