import { ApplicationConfig } from '@angular/core';
import { provideRouter, withHashLocation, withViewTransitions } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { routes } from './app.routes';
import { fausseApiInterceptor } from './maquette/fausse-api';

// Configuration de la MAQUETTE EN LIGNE (ng build --configuration maquette) :
// - les appels à l'API sont servis par une fausse API en mémoire (données fictives) ;
// - les URL utilisent "#" (…/#/calendrier) pour fonctionner sur un hébergement statique
//   comme GitHub Pages, qui ne sait pas renvoyer index.html pour /calendrier.
export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes, withViewTransitions(), withHashLocation()),
    provideHttpClient(withInterceptors([fausseApiInterceptor]))
  ]
};
