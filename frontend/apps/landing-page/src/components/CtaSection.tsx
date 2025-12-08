import Link from 'next/link';
import { ArrowRight } from 'lucide-react';
import { getLandingContent } from '@/lib/api';

export async function CtaSection() {
  const content = await getLandingContent();
  const cta = content?.cta;

  const heading = cta?.heading || 'Ready to Transform Your Kindergarten?';
  const description = cta?.description || 'Join thousands of early education providers who trust NanoKids to manage their operations.';
  const buttonText = cta?.buttonText || 'Start Your Free Trial';
  const buttonLink = cta?.buttonLink || '/signup';

  return (
    <section className="section-padding bg-gradient-to-r from-blue-400 to-green-400">
      <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 text-center">
        <h2 className="text-4xl sm:text-5xl lg:text-6xl font-heading font-extrabold text-white mb-6">
          {heading}
        </h2>
        <p className="text-xl text-white/90 mb-10 max-w-3xl mx-auto">
          {description}
        </p>
        <Link
          href={buttonLink}
          className="inline-flex items-center btn-primary text-xl px-12 py-4"
        >
          {buttonText}
          <ArrowRight className="ml-3 w-6 h-6" />
        </Link>
      </div>
    </section>
  );
}
