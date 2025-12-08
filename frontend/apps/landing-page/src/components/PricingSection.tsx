import Link from 'next/link';
import { Check, Sparkles } from 'lucide-react';
import { getPlans } from '@/lib/api';

export async function PricingSection() {
  const plans = await getPlans();

  return (
    <section id="pricing" className="section-padding bg-white">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Section Header */}
        <div className="text-center mb-16">
          <h2 className="text-4xl sm:text-5xl font-heading font-extrabold text-gray-800 mb-4">
            Simple, Transparent Pricing
          </h2>
          <p className="text-xl text-gray-600 max-w-3xl mx-auto">
            Choose the perfect plan for your kindergarten. All plans include a 14-day free trial.
          </p>
        </div>

        {/* Pricing Cards */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-8 lg:gap-12">
          {plans.map((plan: any) => {
            const isFeatured = plan.isFeatured || plan.badgeText;
            const price = plan.salePrice || plan.regularPrice;
            const originalPrice = plan.salePrice ? plan.regularPrice : null;

            return (
              <div
                key={plan.id}
                className={`card-block p-8 relative ${
                  isFeatured ? 'ring-4 ring-blue-400 shadow-2xl' : ''
                }`}
              >
                {/* Badge */}
                {plan.badgeText && (
                  <div className="absolute -top-4 left-1/2 -translate-x-1/2">
                    <div className="bg-yellow-400 text-gray-800 font-heading font-extrabold px-6 py-2 rounded-full shadow-lg flex items-center">
                      <Sparkles className="w-4 h-4 mr-2" />
                      {plan.badgeText}
                    </div>
                  </div>
                )}

                {/* Plan Name */}
                <h3 className="text-3xl font-heading font-extrabold text-gray-800 mb-2 text-center">
                  {plan.name}
                </h3>

                {/* Description */}
                <p className="text-gray-600 text-center mb-6">
                  {plan.description}
                </p>

                {/* Price */}
                <div className="text-center mb-8">
                  <div className="flex items-baseline justify-center gap-2">
                    {originalPrice && (
                      <span className="text-2xl text-gray-400 line-through font-semibold">
                        ${originalPrice}
                      </span>
                    )}
                    <span className="text-5xl font-heading font-extrabold text-gray-800">
                      ${price}
                    </span>
                    <span className="text-gray-600">/month</span>
                  </div>
                </div>

                {/* Features */}
                <ul className="space-y-4 mb-8">
                  <li className="flex items-start">
                    <Check className="w-6 h-6 text-green-400 mr-3 flex-shrink-0 mt-0.5" />
                    <span className="text-gray-700">
                      Up to {plan.studentLimit} students
                    </span>
                  </li>
                  <li className="flex items-start">
                    <Check className="w-6 h-6 text-green-400 mr-3 flex-shrink-0 mt-0.5" />
                    <span className="text-gray-700">
                      {plan.branchLimit} branch{plan.branchLimit > 1 ? 'es' : ''}
                    </span>
                  </li>
                  <li className="flex items-start">
                    <Check className="w-6 h-6 text-green-400 mr-3 flex-shrink-0 mt-0.5" />
                    <span className="text-gray-700">
                      {plan.teacherLimit} teachers
                    </span>
                  </li>
                  <li className="flex items-start">
                    <Check className="w-6 h-6 text-green-400 mr-3 flex-shrink-0 mt-0.5" />
                    <span className="text-gray-700">
                      {plan.classLimit} classes
                    </span>
                  </li>
                  {plan.hasFreeTrial && (
                    <li className="flex items-start">
                      <Check className="w-6 h-6 text-green-400 mr-3 flex-shrink-0 mt-0.5" />
                      <span className="text-gray-700">
                        {plan.freeTrialPeriodDays}-day free trial
                      </span>
                    </li>
                  )}
                </ul>

                {/* CTA Button */}
                <Link
                  href={`/signup?plan=${plan.id}`}
                  className={`block text-center py-4 px-6 rounded-full font-heading font-bold text-lg transition-all duration-300 ${
                    isFeatured
                      ? 'bg-blue-400 text-white hover:bg-blue-500 hover:shadow-lg'
                      : 'bg-gray-100 text-gray-800 hover:bg-gray-200'
                  }`}
                >
                  Get Started
                </Link>
              </div>
            );
          })}
        </div>
      </div>
    </section>
  );
}
