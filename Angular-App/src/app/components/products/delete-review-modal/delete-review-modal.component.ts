import { Component, Input } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { ReviewService } from 'src/app/core/services/review/review.service';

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
    private reviewsService: ReviewService
  ) { }

  delete() {
    this.reviewsService.deleteReview(this.reviewId, this.productId, this.activeModal);
  }
}
