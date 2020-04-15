import { Component, Input } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { ReviewsService } from 'src/app/core/services/reviews/reviews.service';

@Component({
  selector: 'app-delete-review-modal',
  templateUrl: './delete-review-modal.component.html',
  styleUrls: ['./delete-review-modal.component.scss']
})
export class DeleteReviewModalComponent {
  @Input() private productId: string;
  @Input() private reviewId: string;

  constructor(
    public activeModal: NgbActiveModal,
    private reviewsService: ReviewsService
  ) { }

  delete() {
    this.reviewsService.deleteReview(this.reviewId, this.productId, this.activeModal);
  }
}
