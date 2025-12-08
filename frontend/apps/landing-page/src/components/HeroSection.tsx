import Link from 'next/link';
import { ArrowRight, Play } from 'lucide-react';
import { getLandingContent } from '@/lib/api';

export async function HeroSection() {
  const content = await getLandingContent();
  const hero = content?.hero;

  const heading = hero?.heading || 'Welcome to NanoKids';
  const subheading = hero?.subheading || 'The Future of Early Childhood Education Management';
  const description = hero?.description || 'Streamline your kindergarten operations with our comprehensive SaaS platform. Built for educators, loved by parents.';
  const primaryButtonText = hero?.primaryButtonText || 'Get Started Free';
  const primaryButtonLink = hero?.primaryButtonLink || '/signup';
  const secondaryButtonText = hero?.secondaryButtonText || 'Watch Demo';
  const secondaryButtonLink = hero?.secondaryButtonLink || '/demo';

  return (
    <section className="relative pt-32 pb-20 md:pt-40 md:pb-32 overflow-hidden bg-gradient-to-br from-blue-50 via-white to-green-50">
      {/* Background Decorative Blobs */}
      <div className="absolute top-20 right-10 w-72 h-72 bg-blue-400/10 rounded-full blur-3xl"></div>
      <div className="absolute bottom-10 left-10 w-96 h-96 bg-green-400/10 rounded-full blur-3xl"></div>

      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 relative z-10">
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-12 items-center">
          {/* Left Content */}
          <div className="text-center lg:text-left">
            <h1 className="text-4xl sm:text-5xl lg:text-6xl font-heading font-extrabold text-gray-800 mb-6 leading-tight">
              {heading}
            </h1>
            <p className="text-xl sm:text-2xl font-heading font-semibold text-blue-400 mb-4">
              {subheading}
            </p>
            <p className="text-lg text-gray-600 mb-8 leading-relaxed">
              {description}
            </p>

            {/* CTA Buttons */}
            <div className="flex flex-col sm:flex-row gap-4 justify-center lg:justify-start">
              <Link href={primaryButtonLink} className="btn-primary inline-flex items-center justify-center">
                {primaryButtonText}
                <ArrowRight className="ml-2 w-5 h-5" />
              </Link>
              <Link href={secondaryButtonLink} className="btn-secondary inline-flex items-center justify-center">
                <Play className="mr-2 w-5 h-5" />
                {secondaryButtonText}
              </Link>
            </div>

            {/* Trust Badges */}
            <div className="mt-12 flex flex-wrap items-center gap-8 justify-center lg:justify-start opacity-70">
              <div className="text-center">
                <p className="text-3xl font-heading font-bold text-gray-800">10,000+</p>
                <p className="text-sm text-gray-600">Happy Students</p>
              </div>
              <div className="text-center">
                <p className="text-3xl font-heading font-bold text-gray-800">500+</p>
                <p className="text-sm text-gray-600">Kindergartens</p>
              </div>
              <div className="text-center">
                <p className="text-3xl font-heading font-bold text-gray-800">99%</p>
                <p className="text-sm text-gray-600">Satisfaction</p>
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
                    Manage with Confidence
                  </p>
                </div>
              </div>
            </div>
            
            {/* Floating Elements */}
            <div className="absolute -top-4 -right-4 w-24 h-24 bg-yellow-400 rounded-2xl flex items-center justify-center shadow-lg transform rotate-12">
              <span className="text-4xl">✨</span>
            </div>
            <div className="absolute -bottom-4 -left-4 w-20 h-20 bg-green-400 rounded-2xl flex items-center justify-center shadow-lg transform -rotate-12">
              <span className="text-3xl">🌟</span>
            </div>
          </div>
        </div>
      </div>
    </section>
  );
}
