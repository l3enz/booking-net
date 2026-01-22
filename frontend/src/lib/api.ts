import { IPublicClientApplication } from "@azure/msal-browser";
import { loginRequest, apiConfig } from "./msalConfig";

export async function fetchWithAuth<T>(
  msalInstance: IPublicClientApplication,
  endpoint: string,
  options?: RequestInit
): Promise<T> {
  const account = msalInstance.getActiveAccount();
  if (!account) {
    throw new Error("No active account! Please sign in first.");
  }

  const response = await msalInstance.acquireTokenSilent({
    ...loginRequest,
    account,
  });

  const res = await fetch(`${apiConfig.backendUrl}${endpoint}`, {
    ...options,
    headers: {
      ...options?.headers,
      Authorization: `Bearer ${response.accessToken}`,
      "Content-Type": "application/json",
    },
  });

  if (!res.ok) {
    throw new Error(`API error: ${res.status} ${res.statusText}`);
  }

  return res.json();
}
