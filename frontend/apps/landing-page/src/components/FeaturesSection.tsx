import { getLandingContent } from '@/lib/api';
import { BookOpen, BarChart3, Users, Shield } from 'lucide-react';

const iconMap: Record<string, any> = {
  'book-open': BookOpen,
  'bar-chart-3': BarChart3,
  'users': Users,
  'shield': Shield,
};

export async function FeaturesSection() {
  const content = await getLandingContent();
  const features = content?.features || [];

  return (
    <section id="features" className="section-padding bg-gray-50">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Section Header */}
        <div className="text-center mb-16">
          <h2 className="text-4xl sm:text-5xl font-heading font-extrabold text-gray-800 mb-4">
            Everything You Need to Succeed
          </h2>
          <p className="text-xl text-gray-600 max-w-3xl mx-auto">
            Powerful features designed specifically for early childhood education centers
          </p>
        </div>

        {/* Features Grid */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-8">
          {features.map((feature: any, index: number) => {
            const Icon = iconMap[feature.iconName || 'book-open'] || BookOpen;
            const colors = [
              { bg: 'bg-blue-100', icon: 'text-blue-400', border: 'hover:border-blue-400' },
              { bg: 'bg-green-100', icon: 'text-green-400', border: 'hover:border-green-400' },
              { bg: 'bg-yellow-100', icon: 'text-yellow-400', border: 'hover:border-yellow-400' },
              { bg: 'bg-blue-100', icon: 'text-blue-400', border: 'hover:border-blue-400' },
            ];
            const color = colors[index % colors.length];

            return (
              <div
                key={feature.id}
                className={`card-block p-8 ${color.border} group`}
              >
                {/* Icon */}
                <div className={`inline-flex items-center justify-center w-16 h-16 ${color.bg} rounded-2xl mb-6 transition-transform duration-300 group-hover:scale-110`}>
                  <Icon className={`w-8 h-8 ${color.icon}`} />
                </div>

                {/* Content */}
                <h3 className="text-2xl font-heading font-bold text-gray-800 mb-3">
                  {feature.title}
                </h3>
                <p className="text-gray-600 leading-relaxed">
                  {feature.description}
                </p>
              </div>
            );
          })}
        </div>
      </div>
    </section>
  );
}
