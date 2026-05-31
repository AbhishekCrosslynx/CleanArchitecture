// Multi-tab authentication synchronization
// Detects when auth token changes in other tabs and notifies Blazor

let dotNetHelper = null;
let authTokenKey = null;

export function initialize(helper, tokenKey) {
    dotNetHelper = helper;
    authTokenKey = tokenKey;

    // Listen for storage changes (only fires when OTHER tabs modify localStorage)
    globalThis.addEventListener('storage', handleStorageChange);

    console.log('Auth sync service initialized');
}

function handleStorageChange(event) {
    // Only care about authToken changes
    if (event.key === authTokenKey) {

        // Always re-read from localStorage to confirm
        const currentToken = localStorage.getItem(authTokenKey);
        // Notify Blazor with the current token value to refresh authentication state
        if (dotNetHelper) {
            dotNetHelper.invokeMethodAsync('OnStorageChanged', event.newValue);
        }
    }
}

export function dispose() {
    globalThis.removeEventListener('storage', handleStorageChange);
    dotNetHelper = null;
    authTokenKey = null;
    console.log('Auth sync service disposed');
}
