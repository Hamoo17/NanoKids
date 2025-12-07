import AppLayout from '@/components/AppLayout';

export default function TenantsLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return <AppLayout>{children}</AppLayout>;
}
