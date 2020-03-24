import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AuthenticationHubModalComponent } from './authentication-hub-modal.component';

describe('AuthenticationHubModalComponent', () => {
  let component: AuthenticationHubModalComponent;
  let fixture: ComponentFixture<AuthenticationHubModalComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AuthenticationHubModalComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AuthenticationHubModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
