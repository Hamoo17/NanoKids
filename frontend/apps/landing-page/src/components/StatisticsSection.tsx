import { getLandingContent } from '@/lib/api';
import { TrendingUp, Users, Award, Globe } from 'lucide-react';

const iconMap: Record<string, any> = {
  'trending-up': TrendingUp,
  'users': Users,
  'award': Award,
  'globe': Globe,
};

export async function StatisticsSection() {
  const content = await getLandingContent();
  const statistics = content?.statistics || [];

  if (statistics.length === 0) {
    return null;
  }

  return (
    <section className="py-16 bg-white">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="grid grid-cols-2 lg:grid-cols-4 gap-8">
          {statistics.map((stat: any) => {
            const Icon = iconMap[stat.iconName || 'trending-up'] || TrendingUp;
            
            return (
              <div key={stat.id} className="text-center">
                <div className="inline-flex items-center justify-center w-16 h-16 bg-blue-100 rounded-2xl mb-4">
                  <Icon className="w-8 h-8 text-blue-400" />
                </div>
                <p className="text-4xl font-heading font-extrabold text-gray-800 mb-2">
                  {stat.value}
                </p>
                <p className="text-gray-600 font-medium">
                  {stat.label}
                </p>
              </div>
            );
          })}
        </div>
      </div>
    </section>
  );
}
