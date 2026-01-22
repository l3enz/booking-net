"use client";

import { MsalProvider as MsalReactProvider } from "@azure/msal-react";
import { PublicClientApplication, EventType } from "@azure/msal-browser";
import { msalConfig } from "@/lib/msalConfig";
import { useEffect, useState } from "react";

const msalInstance = new PublicClientApplication(msalConfig);

// Flag to prevent multiple initializations (React Strict Mode calls useEffect twice)
let isInitializing = false;
let isAlreadyInitialized = false;

export function MsalProvider({ children }: { children: React.ReactNode }) {
  const [isInitialized, setIsInitialized] = useState(isAlreadyInitialized);

  useEffect(() => {
    if (isInitializing || isAlreadyInitialized) {
      if (isAlreadyInitialized) {
        setIsInitialized(true);
      }
      return;
    }

    isInitializing = true;

    const initializeMsal = async () => {
      try {
        await msalInstance.initialize();

        // Handle redirect promise (important for popup/redirect flows)
        await msalInstance.handleRedirectPromise().catch(() => {
          // Ignore errors from handleRedirectPromise - they're usually harmless
        });

        const accounts = msalInstance.getAllAccounts();
        if (accounts.length > 0) {
          msalInstance.setActiveAccount(accounts[0]);
        }

        msalInstance.addEventCallback((event) => {
          if (event.eventType === EventType.LOGIN_SUCCESS && event.payload) {
            const payload = event.payload as {
              account: ReturnType<typeof msalInstance.getActiveAccount>;
            };
            msalInstance.setActiveAccount(payload.account);
          }
        });

        isAlreadyInitialized = true;
        setIsInitialized(true);
      } catch (error) {
        console.error("MSAL initialization error:", error);
      } finally {
        isInitializing = false;
      }
    };

    initializeMsal();
  }, []);

  if (!isInitialized) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-gray-900"></div>
      </div>
    );
  }

  return (
    <MsalReactProvider instance={msalInstance}>{children}</MsalReactProvider>
  );
}
