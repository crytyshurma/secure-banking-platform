import axios from 'axios';

// One axios instance for the whole app. Every feature file in src/api uses it.
// The API address comes from VITE_API_URL (see .env.example), with a local default.
const client = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'http://localhost:5155',
});

export default client;
