import { test, expect } from '@playwright/test';

const baseUrl = process.env.BASE_URL ?? 'http://localhost:4200';

async function login(page) {
  await page.goto(`${baseUrl}/auth/login`);
  await page.fill('input[formcontrolname="email"]', 'demo@example.com');
  await page.fill('input[formcontrolname="password"]', 'Password!23');
  await page.click('button:has-text("Giriş Yap")');
}

test.describe('Authentication flow', () => {
  test('should redirect unauthenticated user to login when visiting dashboard', async ({ page }) => {
    await page.goto(`${baseUrl}/dashboard`);
    await expect(page).toHaveURL(/auth\/login/);
  });

  test('should allow user to login and see dashboard', async ({ page }) => {
    await login(page);
    await expect(page).toHaveURL(/dashboard/);
    await expect(page.locator('h1')).toContainText('Öğrenme Panosu');
  });
});
