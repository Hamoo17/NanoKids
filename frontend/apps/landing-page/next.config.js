/** @type {import('next').NextConfig} */
const nextConfig = {
  output: 'export',
  reactStrictMode: true,
  transpilePackages: ['@nanokids/api-client'],
  images: {
    unoptimized: true,
  },
}

module.exports = nextConfig
