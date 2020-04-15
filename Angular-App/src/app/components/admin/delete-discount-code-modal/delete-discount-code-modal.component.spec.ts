import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DeleteDiscountCodeModalComponent } from './delete-discount-code-modal.component';

describe('DeleteDiscountCodeModalComponent', () => {
  let component: DeleteDiscountCodeModalComponent;
  let fixture: ComponentFixture<DeleteDiscountCodeModalComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DeleteDiscountCodeModalComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DeleteDiscountCodeModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
