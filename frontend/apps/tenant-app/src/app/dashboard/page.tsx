'use client';

import { useEffect, useState } from 'react';
import { useTranslations } from 'next-intl';
import { createApiClient } from '@nanokids/api-client';
import { getApiBaseUrl } from '@/lib/api-utils';

export default function DashboardPage() {
  const [user, setUser] = useState<any>(null);
  const t = useTranslations('dashboard');

  useEffect(() => {
    const userStr = localStorage.getItem('tenant_user');
    if (userStr) {
      setUser(JSON.parse(userStr));
    }

    // Example: Initialize API client with dynamic base URL
    const baseURL = getApiBaseUrl();
    const api = createApiClient({
      baseURL,
      getToken: () => localStorage.getItem('tenant_token'),
      getTenantId: () => localStorage.getItem('tenant_id'),
    });
    
    // You can now use api for fetching dashboard data
  }, []);

  const stats = [
    {
      name: t('totalStudents'),
      value: '156',
      change: '+12%',
      changeType: 'increase',
      icon: (
        <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
        </svg>
      ),
      bgColor: 'bg-blue-100',
      iconColor: 'text-blue-600',
    },
    {
      name: t('totalClasses'),
      value: '8',
      change: '+2',
      changeType: 'increase',
      icon: (
        <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19 21V5a2 2 0 00-2-2H7a2 2 0 00-2 2v16m14 0h2m-2 0h-5m-9 0H3m2 0h5M9 7h1m-1 4h1m4-4h1m-1 4h1m-5 10v-5a1 1 0 011-1h2a1 1 0 011 1v5m-4 0h4" />
        </svg>
      ),
      bgColor: 'bg-green-100',
      iconColor: 'text-green-600',
    },
    {
      name: t('totalStaff'),
      value: '24',
      change: '+3',
      changeType: 'increase',
      icon: (
        <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
        </svg>
      ),
      bgColor: 'bg-purple-100',
      iconColor: 'text-purple-600',
    },
    {
      name: t('attendanceRate'),
      value: '94%',
      change: '+2.5%',
      changeType: 'increase',
      icon: (
        <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
        </svg>
      ),
      bgColor: 'bg-yellow-100',
      iconColor: 'text-yellow-600',
    },
  ];

  return (
    <div>
      {/* Welcome Section */}
      <div className="mb-6 sm:mb-8">
        <h1 className="text-2xl sm:text-3xl lg:text-4xl font-bold text-gray-900">
          {t('welcome')}, {user?.fullName?.split(' ')[0] || ''}! 👋
        </h1>
        <p className="mt-2 text-sm sm:text-base text-gray-600">
          {t('welcomeMessage')}
        </p>
      </div>

      {/* Stats Grid - Responsive */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 sm:gap-6 mb-6 sm:mb-8">
        {stats.map((stat) => (
          <div
            key={stat.name}
            className="bg-white rounded-lg sm:rounded-xl shadow hover:shadow-lg transition-shadow p-4 sm:p-6"
          >
            <div className="flex items-center justify-between">
              <div className="flex-1">
                <p className="text-xs sm:text-sm font-medium text-gray-600 mb-1">{stat.name}</p>
                <p className="text-2xl sm:text-3xl font-bold text-gray-900">{stat.value}</p>
                <p className={`text-xs sm:text-sm mt-2 ${
                  stat.changeType === 'increase' ? 'text-green-600' : 'text-red-600'
                }`}>
                  {stat.change} {t('fromLastMonth')}
                </p>
              </div>
              <div className={`p-3 rounded-full ${stat.bgColor}`}>
                <div className={stat.iconColor}>{stat.icon}</div>
              </div>
            </div>
          </div>
        ))}
      </div>

      {/* Two Column Layout - Responsive */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-4 sm:gap-6">
        {/* Recent Activity */}
        <div className="bg-white rounded-lg sm:rounded-xl shadow p-4 sm:p-6">
          <h3 className="text-lg sm:text-xl font-semibold text-gray-900 mb-4">{t('recentActivity')}</h3>
          <div className="space-y-4">
            {[
              { action: t('newStudentEnrolled'), student: 'Emma Johnson', time: `2 ${t('hoursAgo')}`, type: 'enrollment' },
              { action: t('classCompleted'), class: 'Rainbow Class', time: `4 ${t('hoursAgo')}`, type: 'class' },
              { action: t('parentMeetingScheduled'), parent: 'John Smith', time: `5 ${t('hoursAgo')}`, type: 'meeting' },
              { action: t('reportCardGenerated'), student: 'Oliver Brown', time: `1 ${t('dayAgo')}`, type: 'report' },
            ].map((activity, idx) => (
              <div key={idx} className="flex items-start gap-3 pb-4 border-b border-gray-100 last:border-0 last:pb-0">
                <div className={`flex-shrink-0 w-8 h-8 sm:w-10 sm:h-10 rounded-full flex items-center justify-center ${
                  activity.type === 'enrollment' ? 'bg-green-100' :
                  activity.type === 'class' ? 'bg-blue-100' :
                  activity.type === 'meeting' ? 'bg-purple-100' :
                  'bg-yellow-100'
                }`}>
                  <svg className={`w-4 h-4 sm:w-5 sm:h-5 ${
                    activity.type === 'enrollment' ? 'text-green-600' :
                    activity.type === 'class' ? 'text-blue-600' :
                    activity.type === 'meeting' ? 'text-purple-600' :
                    'text-yellow-600'
                  }`} fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M5 13l4 4L19 7" />
                  </svg>
                </div>
                <div className="flex-1 min-w-0">
                  <p className="text-xs sm:text-sm font-medium text-gray-900 truncate">{activity.action}</p>
                  <p className="text-xs sm:text-sm text-gray-600 truncate">{activity.student || activity.class || activity.parent}</p>
                  <p className="text-xs text-gray-500 mt-1">{activity.time}</p>
                </div>
              </div>
            ))}
          </div>
        </div>

        {/* Quick Actions */}
        <div className="bg-white rounded-lg sm:rounded-xl shadow p-4 sm:p-6">
          <h3 className="text-lg sm:text-xl font-semibold text-gray-900 mb-4">{t('quickActions')}</h3>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 sm:gap-4">
            <button className="flex flex-col items-center justify-center p-4 sm:p-6 border-2 border-gray-200 rounded-lg hover:border-green-500 hover:bg-green-50 transition-all group">
              <svg className="w-8 h-8 sm:w-10 sm:h-10 text-gray-400 group-hover:text-green-600 mb-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M18 9v3m0 0v3m0-3h3m-3 0h-3m-2-5a4 4 0 11-8 0 4 4 0 018 0zM3 20a6 6 0 0112 0v1H3v-1z" />
              </svg>
              <span className="text-xs sm:text-sm font-medium text-gray-700 group-hover:text-green-700">{t('addStudent')}</span>
            </button>

            <button className="flex flex-col items-center justify-center p-4 sm:p-6 border-2 border-gray-200 rounded-lg hover:border-blue-500 hover:bg-blue-50 transition-all group">
              <svg className="w-8 h-8 sm:w-10 sm:h-10 text-gray-400 group-hover:text-blue-600 mb-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-3 7h3m-3 4h3m-6-4h.01M9 16h.01" />
              </svg>
              <span className="text-xs sm:text-sm font-medium text-gray-700 group-hover:text-blue-700">{t('takeAttendance')}</span>
            </button>

            <button className="flex flex-col items-center justify-center p-4 sm:p-6 border-2 border-gray-200 rounded-lg hover:border-purple-500 hover:bg-purple-50 transition-all group">
              <svg className="w-8 h-8 sm:w-10 sm:h-10 text-gray-400 group-hover:text-purple-600 mb-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
              </svg>
              <span className="text-xs sm:text-sm font-medium text-gray-700 group-hover:text-purple-700">{t('scheduleEvent')}</span>
            </button>

            <button className="flex flex-col items-center justify-center p-4 sm:p-6 border-2 border-gray-200 rounded-lg hover:border-yellow-500 hover:bg-yellow-50 transition-all group">
              <svg className="w-8 h-8 sm:w-10 sm:h-10 text-gray-400 group-hover:text-yellow-600 mb-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
              </svg>
              <span className="text-xs sm:text-sm font-medium text-gray-700 group-hover:text-yellow-700">{t('generateReport')}</span>
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
