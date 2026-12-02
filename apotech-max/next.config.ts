import type { NextConfig } from "next";

const rawApiUrl = process.env.NEXT_PUBLIC_API_URL || process.env.NEXT_PUBLIC_API_BASE_URL || 'http://localhost:5075/api';
const backendBase = rawApiUrl.replace(/\/api\/?$/, '');

const nextConfig: NextConfig = {
  output: 'standalone',
  async rewrites() {
    return [
      {
        source: '/api/ansi/:path*',
        destination: `${backendBase}/api/ansi/:path*`
      },
      {
        source: '/api/verification/:path*',
        destination: `${backendBase}/api/verification/:path*`
      },
      {
        source: '/api/users/:path*',
        destination: `${backendBase}/api/users/:path*`
      }
    ];
  }
};

export default nextConfig;
