import AppLayout from '@/components/AppLayout';

export default function ClassesLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return <AppLayout>{children}</AppLayout>;
}
