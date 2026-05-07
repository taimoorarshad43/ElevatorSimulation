import type {
  SimulationConfiguration,
  SystemStateSnapshot,
} from "./types";

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? "http://localhost:5225";

type JsonLike = Record<string, unknown>;

async function requestJson<T>(
  path: string,
  init?: RequestInit,
): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    headers: {
      "Content-Type": "application/json",
      ...(init?.headers ?? {}),
    },
    ...init,
  });

  if (!response.ok) {
    let message = `Request failed (${response.status})`;
    try {
      const payload = (await response.json()) as JsonLike;
      if (typeof payload.error === "string") {
        message = payload.error;
      }
    } catch {
      // Keep the fallback message if we cannot parse JSON.
    }
    throw new Error(message);
  }

  return (await response.json()) as T;
}

export const simulationApi = {
  getState(): Promise<SystemStateSnapshot> {
    return requestJson<SystemStateSnapshot>("/api/simulation/state");
  },

  getConfiguration(): Promise<SimulationConfiguration> {
    return requestJson<SimulationConfiguration>("/api/simulation/config");
  },

  configureSimulation(
    configuration: SimulationConfiguration,
  ): Promise<SystemStateSnapshot> {
    return requestJson<SystemStateSnapshot>("/api/simulation/config", {
      method: "POST",
      body: JSON.stringify(configuration),
    });
  },

  resetSimulation(): Promise<SystemStateSnapshot> {
    return requestJson<SystemStateSnapshot>("/api/simulation/reset", {
      method: "POST",
    });
  },

  addPerson(startFloor: number, destinationFloor: number): Promise<SystemStateSnapshot> {
    return requestJson<SystemStateSnapshot>("/api/simulation/people", {
      method: "POST",
      body: JSON.stringify({
        startFloor,
        destinationFloor,
      }),
    });
  },

  stepSimulation(count: number): Promise<SystemStateSnapshot> {
    return requestJson<SystemStateSnapshot>("/api/simulation/steps", {
      method: "POST",
      body: JSON.stringify({ count }),
    });
  },
};
