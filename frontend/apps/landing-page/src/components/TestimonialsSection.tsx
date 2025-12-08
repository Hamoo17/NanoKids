import { getLandingContent } from '@/lib/api';
import { Star } from 'lucide-react';

export async function TestimonialsSection() {
  const content = await getLandingContent();
  const testimonials = content?.testimonials || [];

  if (testimonials.length === 0) {
    return null;
  }

  return (
    <section id="testimonials" className="section-padding bg-gray-50">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Section Header */}
        <div className="text-center mb-16">
          <h2 className="text-4xl sm:text-5xl font-heading font-extrabold text-gray-800 mb-4">
            Loved by Educators Worldwide
          </h2>
          <p className="text-xl text-gray-600 max-w-3xl mx-auto">
            See what kindergarten directors and teachers are saying about NanoKids
          </p>
        </div>

        {/* Testimonials Grid */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
          {testimonials.map((testimonial: any) => (
            <div key={testimonial.id} className="card-block p-8">
              {/* Stars */}
              <div className="flex items-center gap-1 mb-4">
                {[...Array(testimonial.rating)].map((_, i) => (
                  <Star key={i} className="w-5 h-5 fill-yellow-400 text-yellow-400" />
                ))}
              </div>

              {/* Content */}
              <p className="text-gray-700 mb-6 leading-relaxed">
                &ldquo;{testimonial.content}&rdquo;
              </p>

              {/* Author */}
              <div className="flex items-center gap-4">
                <div className="w-12 h-12 bg-blue-100 rounded-full flex items-center justify-center">
                  <span className="text-2xl font-heading font-bold text-blue-400">
                    {testimonial.customerName[0]}
                  </span>
                </div>
                <div>
                  <p className="font-heading font-bold text-gray-800">
                    {testimonial.customerName}
                  </p>
                  <p className="text-sm text-gray-600">
                    {testimonial.customerTitle}{testimonial.customerCompany && `, ${testimonial.customerCompany}`}
                  </p>
                </div>
              </div>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}
