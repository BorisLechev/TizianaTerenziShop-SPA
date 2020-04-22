import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { SubscribeService } from 'src/app/core/services/subscribe/subscribe.service';
import { SubscribeToNewslettersModel } from '../models/SubscribeToNewsletters';

@Component({
  selector: 'app-subscribe-newsletter',
  templateUrl: './subscribe-newsletter.component.html',
  styleUrls: ['./subscribe-newsletter.component.scss']
})
export class SubscribeNewsletterComponent implements OnInit {
  subscribeNewsletterForm;

  constructor(
    private subscribeService: SubscribeService,
    private fb: FormBuilder
  ) { }

  ngOnInit(): void {
    this.subscribeNewsletterForm = this.fb.group({ // group група от много полета form отива в <form> html
      // какво има в полето и валидатори required, че е зад. полето във втори масив, защото иначе 3-я аргумент е асинхронен валидатор
      email: ['', [Validators.required, Validators.pattern(/^(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|"(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21\x23-\x5b\x5d-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])*")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-z0-9-]*[a-z0-9]:(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21-\x5a\x53-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])+)\])$/)]], // отива в formControlName на input fullName
    });
  }

  get f() {
    return this.subscribeNewsletterForm.controls;
  }

  get invalid() {
    return this.subscribeNewsletterForm.invalid;
  }

  subscribe() {
    if (this.subscribeNewsletterForm.invalid) {
      return;
    }

    const email: SubscribeToNewslettersModel = Object.assign({}, this.subscribeNewsletterForm.value);
    this.subscribeNewsletterForm.reset();

    this.subscribeService.subscribeToNewsletters(email);
  }
}
