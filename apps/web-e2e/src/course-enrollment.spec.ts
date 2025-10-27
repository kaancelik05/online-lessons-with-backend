import { test, expect } from '@playwright/test';

const baseUrl = process.env.BASE_URL ?? 'http://localhost:4200';

async function login(page) {
  await page.goto(`${baseUrl}/auth/login`);
  await page.fill('input[formcontrolname="email"]', 'demo@example.com');
  await page.fill('input[formcontrolname="password"]', 'Password!23');
  await page.click('button:has-text("Giriş Yap")');
  await expect(page).toHaveURL(/dashboard/);
}

test.describe('Course enrollment', () => {
  test('should enroll in course and update progress', async ({ page }) => {
    await login(page);

    await page.goto(`${baseUrl}/courses`);
    await expect(page.locator('h1')).toContainText('Kurs Kataloğu');

    const firstCourse = page.locator('.courses__card').first();
    await firstCourse.click();

    await expect(page.locator('h1')).toHaveCount(1);

    const enrollButton = page.locator('button:has-text("Kursa Katıl")');
    if (await enrollButton.isVisible()) {
      await enrollButton.click();
    }

    await expect(page.locator('h2')).toContainText('İlerleme');

    const firstCheckbox = page.locator('mat-checkbox').first();
    await firstCheckbox.click();

    await expect(page.locator('mat-progress-bar')).toHaveAttribute('aria-valuenow');
  });
});
