import React, { useState } from "react";
import { login } from "../services/api";

function Login() {
  const [cle, setCle] = useState("");
  const [motDePasse, setMotDePasse] = useState("");
  const [message, setMessage] = useState("");

  const handleLogin = async (e) => {
    e.preventDefault();
    try {
      const data = await login(cle, motDePasse);

      // تخزين token و userData
      localStorage.setItem("token", data.token);
      localStorage.setItem("userData", JSON.stringify(data.userData));

      setMessage("✅ Connexion réussie !");
      console.log("Utilisateur:", data);
      const userData = JSON.parse(localStorage.getItem("userData"));
      console.log("Nom:", userData?.nom);

    } catch (error) {
      setMessage("❌ Échec de connexion !");
    }
  };

  return (
    <div className="flex items-center justify-center min-h-screen bg-gray-100">
      <form
        onSubmit={handleLogin}
        className="bg-white p-8 rounded-2xl shadow-lg w-96"
      >
        <h2 className="text-2xl font-bold mb-6 text-center">🔐 Login</h2>

        <input
          type="text"
          placeholder="Clé"
          value={cle}
          onChange={(e) => setCle(e.target.value)}
          className="w-full p-3 mb-4 border rounded-xl"
        />

        <input
          type="password"
          placeholder="Mot de passe"
          value={motDePasse}
          onChange={(e) => setMotDePasse(e.target.value)}
          className="w-full p-3 mb-4 border rounded-xl"
        />

        <button
          type="submit"
          className="w-full bg-blue-600 text-white py-3 rounded-xl hover:bg-blue-700 transition"
        >
          Se connecter
        </button>

        {message && (
          <p className="mt-4 text-center font-medium text-gray-600">{message}</p>
        )}
      </form>
    </div>
  );
}

export default Login;
