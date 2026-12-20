import { Component, inject } from '@angular/core';
import { MenuBar } from '../menu-bar/menu-bar';

@Component({
  imports: [ MenuBar],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {}
