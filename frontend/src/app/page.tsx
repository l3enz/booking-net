"use client";

import { AuthButton } from "@/components/AuthButton";
import { useIsAuthenticated, useMsal } from "@azure/msal-react";
import { useState } from "react";
import { fetchWithAuth } from "@/lib/api";

interface UserInfo {
  id: string;
  email: string;
  displayName: string | null;
}

export default function Home() {
  const isAuthenticated = useIsAuthenticated();
  const { instance } = useMsal();
  const [userInfo, setUserInfo] = useState<UserInfo | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchUserInfo = async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await fetchWithAuth<UserInfo>(instance, "/api/auth/me");
      setUserInfo(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to fetch user info");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen bg-gray-50">
      <header className="bg-white shadow">
        <div className="max-w-7xl mx-auto px-4 py-4 sm:px-6 lg:px-8 flex justify-between items-center">
          <h1 className="text-xl font-bold text-gray-900">Booking App</h1>
          <AuthButton />
        </div>
      </header>

      <main className="max-w-7xl mx-auto px-4 py-8 sm:px-6 lg:px-8">
        {isAuthenticated ? (
          <div className="bg-white rounded-lg shadow p-6">
            <h2 className="text-lg font-semibold mb-4">Welcome!</h2>
            <p className="text-gray-600 mb-4">
              You are logged in with Azure AD.
            </p>

            <button
              onClick={fetchUserInfo}
              disabled={loading}
              className="px-4 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:opacity-50"
            >
              {loading ? "Loading..." : "Fetch User Info from Backend"}
            </button>

            {error && (
              <div className="mt-4 p-4 bg-red-50 text-red-700 rounded-md">
                {error}
              </div>
            )}

            {userInfo && (
              <div className="mt-4 p-4 bg-gray-50 rounded-md">
                <h3 className="font-medium mb-2">User Info from Backend:</h3>
                <pre className="text-sm text-gray-700">
                  {JSON.stringify(userInfo, null, 2)}
                </pre>
              </div>
            )}
          </div>
        ) : (
          <div className="text-center py-12">
            <h2 className="text-2xl font-bold text-gray-900 mb-4">
              Welcome to Booking App
            </h2>
            <p className="text-gray-600 mb-6">
              Please sign in with your Microsoft account to continue.
            </p>
          </div>
        )}
      </main>
    </div>
  );
}
