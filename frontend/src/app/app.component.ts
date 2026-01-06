import { Component } from '@angular/core';
import { RouterOutlet, RouterModule } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterModule],
  template: `
    <div class="container">
      <header style="text-align: center; margin-bottom: 32px; color: white;">
        <h1 style="font-size: 2.5rem; margin-bottom: 8px;">Gerenciar Propostas de Seguro</h1>
        <p style="font-size: 1.1rem; opacity: 0.9;">Sistema de gerenciamento de propostas e contratações</p>
        <nav style="margin-top: 20px;">
          <a routerLink="/propostas" routerLinkActive="active" class="nav-link">Propostas</a>
          <a routerLink="/contratacoes" routerLinkActive="active" class="nav-link">Contratações</a>
        </nav>
      </header>
      <router-outlet></router-outlet>
    </div>
  `,
  styles: [`
    .nav-link {
      display: inline-block;
      padding: 10px 20px;
      margin: 0 10px;
      color: white;
      text-decoration: none;
      border-radius: 6px;
      background: rgba(255, 255, 255, 0.2);
      transition: all 0.3s;
    }
    .nav-link:hover, .nav-link.active {
      background: rgba(255, 255, 255, 0.3);
    }
  `]
})
export class AppComponent {
  title = 'gerenciar-propostas-app';
}
