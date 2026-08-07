import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';

bootstrapApplication(App, appConfig)
  .catch((err) => {
    console.error('Bootstrap error:', err);
    document.body.innerHTML = `
      <div style="padding:2rem;font-family:sans-serif;color:#c00">
        <h2>Erreur de démarrage</h2>
        <pre>${err?.message ?? JSON.stringify(err, null, 2)}</pre>
        <p>Vérifier que Keycloak tourne sur <a href="http://localhost:8080">http://localhost:8080</a></p>
      </div>`;
  });
