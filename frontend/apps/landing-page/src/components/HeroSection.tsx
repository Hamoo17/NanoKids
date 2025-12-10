'use client';

import { useEffect, useState } from 'react';
import Link from 'next/link';
import { ArrowRight, Play } from 'lucide-react';
import { useTranslations } from 'next-intl';

export function HeroSection() {
  const t = useTranslations('hero');
  const [isRtl, setIsRtl] = useState(false);

  useEffect(() => {
    setIsRtl(document.documentElement.dir === 'rtl');
    const observer = new MutationObserver(() => {
      setIsRtl(document.documentElement.dir === 'rtl');
    });
    observer.observe(document.documentElement, { attributes: true });
    return () => observer.disconnect();
  }, []);

  return (
    <section className="relative pt-32 pb-20 md:pt-40 md:pb-32 overflow-hidden bg-gradient-to-br from-blue-50 via-white to-green-50">
      {/* Background Decorative Blobs */}
      <div className={`absolute top-20 ${isRtl ? 'left-10' : 'right-10'} w-72 h-72 bg-blue-400/10 rounded-full blur-3xl`}></div>
      <div className={`absolute bottom-10 ${isRtl ? 'right-10' : 'left-10'} w-96 h-96 bg-green-400/10 rounded-full blur-3xl`}></div>

      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 relative z-10">
        <div className={`grid grid-cols-1 lg:grid-cols-2 gap-12 items-center ${isRtl ? 'lg:flex-row-reverse' : ''}`}>
          {/* Left Content */}
          <div className={`text-center ${isRtl ? 'lg:text-right' : 'lg:text-left'}`}>
            <h1 className="text-4xl sm:text-5xl lg:text-6xl font-heading font-extrabold text-gray-800 mb-6 leading-tight">
              {t('heading')}
            </h1>
            <p className="text-xl sm:text-2xl font-heading font-semibold text-blue-400 mb-4">
              {t('subheading')}
            </p>
            <p className="text-lg text-gray-600 mb-8 leading-relaxed">
              {t('description')}
            </p>

            {/* CTA Buttons */}
            <div className={`flex flex-col sm:flex-row gap-4 justify-center ${isRtl ? 'lg:justify-end' : 'lg:justify-start'}`}>
              <Link href="/signup" className={`btn-primary inline-flex items-center justify-center ${isRtl ? 'flex-row-reverse' : ''}`}>
                {t('primaryButton')}
                <ArrowRight className={`w-5 h-5 ${isRtl ? 'mr-2 rotate-180' : 'ml-2'}`} />
              </Link>
              <Link href="/demo" className={`btn-secondary inline-flex items-center justify-center ${isRtl ? 'flex-row-reverse' : ''}`}>
                <Play className={`w-5 h-5 ${isRtl ? 'ml-2' : 'mr-2'}`} />
                {t('secondaryButton')}
              </Link>
            </div>

            {/* Trust Badges */}
            <div className={`mt-12 flex flex-wrap items-center gap-8 justify-center ${isRtl ? 'lg:justify-end' : 'lg:justify-start'} opacity-70`}>
              <div className="text-center">
                <p className="text-3xl font-heading font-bold text-gray-800">{t('stats.students')}</p>
                <p className="text-sm text-gray-600">{t('stats.studentsLabel')}</p>
              </div>
              <div className="text-center">
                <p className="text-3xl font-heading font-bold text-gray-800">{t('stats.kindergartens')}</p>
                <p className="text-sm text-gray-600">{t('stats.kindergartensLabel')}</p>
              </div>
              <div className="text-center">
                <p className="text-3xl font-heading font-bold text-gray-800">{t('stats.satisfaction')}</p>
                <p className="text-sm text-gray-600">{t('stats.satisfactionLabel')}</p>
              </div>
            </div>
          </div>

          {/* Right Image/Illustration */}
          <div className="relative">
            <div className="card-block p-8 bg-gradient-to-br from-blue-400/20 to-green-400/20">
              <div className="aspect-square bg-white rounded-3xl flex items-center justify-center">
                <div className="text-center p-8">
                  <div className="w-32 h-32 mx-auto bg-blue-400 rounded-full flex items-center justify-center mb-4">
                    <span className="text-6xl">🎓</span>
                  </div>
                  <p className="text-2xl font-heading font-bold text-gray-800">
                    {t('imageCaption')}
                  </p>
                </div>
              </div>
            </div>
            
            {/* Floating Elements */}
            <div className={`absolute -top-4 ${isRtl ? '-left-4' : '-right-4'} w-24 h-24 bg-yellow-400 rounded-2xl flex items-center justify-center shadow-lg transform ${isRtl ? '-rotate-12' : 'rotate-12'}`}>
              <span className="text-4xl">✨</span>
            </div>
            <div className={`absolute -bottom-4 ${isRtl ? '-right-4' : '-left-4'} w-20 h-20 bg-green-400 rounded-2xl flex items-center justify-center shadow-lg transform ${isRtl ? 'rotate-12' : '-rotate-12'}`}>
              <span className="text-3xl">🌟</span>
            </div>
          </div>
        </div>
      </div>
    </section>
  );
}
