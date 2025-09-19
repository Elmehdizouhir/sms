const API_URL = "http://localhost:5006/api"; // غيّر للـ URL ديالك

export async function login(cle, motDePasse) {
  const response = await fetch(`${API_URL}/Account/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ cle, motDePasse }),
  });

  if (!response.ok) {
    throw new Error("Erreur de connexion");
  }

  return await response.json();
}
