import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { Review } from 'src/app/components/shared/models/Review';
import { ReviewsService } from 'src/app/core/services/reviews/reviews.service';

@Component({
  selector: 'app-review-create',
  templateUrl: './review-create.component.html',
  styleUrls: ['./review-create.component.scss']
})
export class ReviewCreateComponent implements OnInit {
  reviewForm: FormGroup;
  @Input() id: string;
  @Input() reviews: Review[];
  
  constructor(
    private fb: FormBuilder,
    private reviewService: ReviewsService,
  ) { }

  ngOnInit(): void {
    this.reviewForm = this.fb.group({
      review: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(1000)]]
    });
  }

  get invalid() {
    return this.reviewForm.invalid;
  }

  get f() {
    return this.reviewForm.controls;
  }

  submitReview() {
    if (this.reviewForm.invalid) {
      return;
    }

    const body = this.reviewForm.value;

    this.reviewService.createReview(body, this.id);
    this.reviewForm.reset();
  }
}
