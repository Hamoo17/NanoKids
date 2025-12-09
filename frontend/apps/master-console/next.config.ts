import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  output: 'export',
  reactStrictMode: true,
  transpilePackages: ['@nanokids/api-client'],
  images: {
    unoptimized: true,
  },
};

export default nextConfig;
