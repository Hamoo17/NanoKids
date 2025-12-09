import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  output: 'export',
  transpilePackages: ['@nanokids/api-client'],
  images: {
    unoptimized: true,
  },
};

export default nextConfig;
