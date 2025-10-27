import { TestBed } from '@angular/core/testing';
import { HomeComponent } from './home.component';

describe('HomeComponent', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HomeComponent],
    });
  });

  it('should render hero title and primary actions', () => {
    const fixture = TestBed.createComponent(HomeComponent);
    fixture.detectChanges();

    const native = fixture.nativeElement as HTMLElement;
    const title = native.querySelector('.home__title');
    const actions = Array.from(native.querySelectorAll('.home__actions a')).map((el) => el.textContent?.trim());

    expect(title?.textContent).toContain('Dil öğrenimini');
    expect(actions).toContain('Hemen Başla');
    expect(actions).toContain('Tüm Kursları Keşfet');
  });
});
