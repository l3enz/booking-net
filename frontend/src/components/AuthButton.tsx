"use client";

import { useMsal, useIsAuthenticated } from "@azure/msal-react";
import { InteractionStatus } from "@azure/msal-browser";
import { loginRequest } from "@/lib/msalConfig";

export function AuthButton() {
  const { instance, accounts, inProgress } = useMsal();
  const isAuthenticated = useIsAuthenticated();

  const handleLogin = () => {
    if (inProgress !== InteractionStatus.None) {
      return;
    }
    instance.loginRedirect(loginRequest);
  };

  const handleLogout = () => {
    if (inProgress !== InteractionStatus.None) {
      return;
    }
    instance.logoutRedirect({
      postLogoutRedirectUri: "/",
    });
  };

  const isLoading = inProgress !== InteractionStatus.None;

  if (isAuthenticated) {
    return (
      <div className="flex items-center gap-4">
        <span className="text-sm text-gray-600">{accounts[0]?.username}</span>
        <button
          onClick={handleLogout}
          disabled={isLoading}
          className="px-4 py-2 text-sm font-medium text-white bg-red-600 rounded-md hover:bg-red-700 focus:outline-none focus:ring-2 focus:ring-red-500 disabled:opacity-50"
        >
          {isLoading ? "Loading..." : "Logout"}
        </button>
      </div>
    );
  }

  return (
    <button
      onClick={handleLogin}
      disabled={isLoading}
      className="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-md hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 disabled:opacity-50"
    >
      {isLoading ? "Loading..." : "Login with Microsoft"}
    </button>
  );
}
