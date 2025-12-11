import AppLayout from '@/components/AppLayout';

export default function ParentsLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return <AppLayout>{children}</AppLayout>;
}
