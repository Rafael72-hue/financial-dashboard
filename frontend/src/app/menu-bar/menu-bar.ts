import { Component, inject } from '@angular/core';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { Icon } from '../icon/icon';

@Component({
  imports: [TranslatePipe, Icon],
  selector: 'menu-bar',
  styleUrl: './menu-bar.css',
  templateUrl: './menu-bar.html',
})
export class MenuBar {
  private translate = inject(TranslateService);

  mudarIdioma(idioma: string) {
    this.translate.use(idioma);
  }

  get idiomaAtual() {
    return this.translate.currentLang();
  }
}
