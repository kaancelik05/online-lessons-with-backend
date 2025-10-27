import { Component, ViewChild } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PageShellComponent } from './page-shell.component';

@Component({
  selector: 'ol-top-bar',
  standalone: true,
  template: `<ng-content></ng-content>`,
})
class TopBarStubComponent {}

@Component({
  standalone: true,
  imports: [PageShellComponent, TopBarStubComponent],
  template: `
    <ol-page-shell>
      <ol-top-bar>Top Bar</ol-top-bar>
      <div ol-page-header>Header Content</div>
      <section>Main Content</section>
    </ol-page-shell>
  `,
})
class HostComponent {
  @ViewChild(PageShellComponent, { static: true })
  pageShell!: PageShellComponent;
}

describe('PageShellComponent', () => {
  let fixture: ComponentFixture<HostComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HostComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(HostComponent);
    fixture.detectChanges();
  });

  it('should render projected header and content', () => {
    const native = fixture.nativeElement as HTMLElement;
    expect(native.querySelector('[ol-page-header]')?.textContent).toContain('Header Content');
    expect(native.querySelector('section')?.textContent).toContain('Main Content');
  });

  it('should project top bar content into the shell top region', () => {
    const native = fixture.nativeElement as HTMLElement;
    const topRegion = native.querySelector('.ol-page-shell__top');

    if (!topRegion) {
      fail('Top region was not rendered');
      return;
    }

    expect(topRegion.textContent).toContain('Top Bar');
  });
});
