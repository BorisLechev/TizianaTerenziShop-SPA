import { TestBed } from '@angular/core/testing';

import { FragranceGroupsService } from './fragrance-groups.service';

describe('FragranceGroupsService', () => {
  let service: FragranceGroupsService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(FragranceGroupsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
