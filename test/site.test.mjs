import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import test from 'node:test';

const html = readFileSync(new URL('../dist/index.html', import.meta.url), 'utf8');
const origin = new URL(process.env.SITE_URL || 'https://jiripolasek.github.io').origin;
const base = `${(process.env.BASE_PATH || '/RegistryEditor').replace(/\/$/, '')}/`;

test('built page resolves local assets and navigation under the configured site base', () => {
  const candidates = [...html.matchAll(/srcset="([^"]+)"/g)].flatMap((match) => match[1].split(',').map((candidate) => candidate.trim().split(/\s+/)[0]));
  const links = [...html.matchAll(/(?:href|src)="([^"]+)"/g)].map((match) => match[1]).concat(candidates);
  assert.ok(links.some((link) => link.endsWith('/logo.svg')));
  assert.ok(links.some((link) => link.endsWith('.css')));

  for (const link of links) {
    assert.ok(!link.startsWith('//'), `Protocol-relative URL: ${link}`);
    if (link.startsWith('#')) {
      assert.ok(html.includes(`id="${link.slice(1)}"`), `Missing anchor: ${link}`);
      continue;
    }

    const url = new URL(link, origin + base);
    if (url.origin !== origin) continue;

    assert.ok(url.pathname.startsWith(base), `Missing base path: ${link}`);
    assert.ok(!url.pathname.includes('//'), `Double slash in asset path: ${link}`);
    const path = url.pathname.slice(base.length) || 'index.html';
    assert.ok(existsSync(resolve('dist', decodeURIComponent(path))), `Missing output: ${link}`);
  }
});


test('social previews use absolute site URLs and the published image dimensions', () => {
  const meta = new Map([...html.matchAll(/<meta (?:name|property)="([^"]+)" content="([^"]*)"/g)].map((match) => [match[1], match[2]]));
  const canonical = new URL(base, origin).href;
  const imageUrl = new URL(`${base}social-preview.png`, origin).href;
  assert.equal(html.match(/<link rel="canonical" href="([^"]+)"/)?.[1], canonical);
  assert.equal(meta.get('og:url'), canonical);
  assert.equal(meta.get('og:type'), 'website');
  assert.equal(meta.get('og:title'), html.match(/<title>([^<]+)<\/title>/)?.[1]);
  assert.equal(meta.get('og:description'), meta.get('description'));
  assert.equal(meta.get('og:image'), imageUrl);
  assert.equal(meta.get('og:image:type'), 'image/png');
  assert.equal(meta.get('twitter:card'), 'summary_large_image');
  assert.equal(meta.get('twitter:title'), meta.get('og:title'));
  assert.equal(meta.get('twitter:description'), meta.get('description'));
  assert.equal(meta.get('twitter:image'), imageUrl);
  assert.ok(meta.get('og:image:alt'));
  assert.equal(meta.get('twitter:image:alt'), meta.get('og:image:alt'));

  const image = readFileSync(resolve('dist', 'social-preview.png'));
  assert.equal(image.toString('hex', 0, 8), '89504e470d0a1a0a');
  assert.equal(Number(meta.get('og:image:width')), image.readUInt32BE(16));
  assert.equal(Number(meta.get('og:image:height')), image.readUInt32BE(20));
});

test('the hero opens on the editor and pairs every named control with one screenshot', () => {
  const hero = html.slice(html.indexOf('id="hero-title"'), html.indexOf('id="features"'));
  const tabs = [...hero.matchAll(/<button [^>]*role="tab"[^>]*>/g)].map(([tag]) => tag);
  const panels = [...hero.matchAll(/<div [^>]*role="tabpanel"[^>]*>/g)].map(([tag]) => tag);
  assert.deepEqual(tabs.map((tag) => tag.match(/aria-label="([^"]+)"/)?.[1]), ['Editor', 'Search', '.reg preview', 'Watches', 'Agent chat']);
  assert.equal(panels.length, tabs.length);
  for (const [index, tab] of tabs.entries()) {
    const panel = panels[index];
    assert.ok(panel.includes(`id="${tab.match(/aria-controls="([^"]+)"/)[1]}"`));
    assert.ok(panel.includes(`aria-labelledby="${tab.match(/id="([^"]+)"/)[1]}"`));
    assert.equal(tab.includes('aria-selected="true"'), index === 0);
    assert.equal(tab.includes('tabindex="0"'), index === 0);
    assert.equal(panel.includes(' inert'), index !== 0);
  }
  assert.equal(hero.match(/data-lightbox/g)?.length, tabs.length);
  assert.match(hero.match(/<img [^>]+>/)[0], /capture-browser-inspector/);
});

test('Agent chat is reachable from the introduction and feature navigation with a screenshot and setup guide', () => {
  const hero = html.slice(html.indexOf('id="hero-title"'), html.indexOf('id="features"'));
  const nav = html.slice(html.indexOf('id="features"'), html.indexOf('</nav>', html.indexOf('id="features"')));
  const chat = html.slice(html.indexOf('id="agent-chat"'), html.indexOf('</section>', html.indexOf('id="agent-chat"')));
  assert.ok(hero.includes('href="#agent-chat"'));
  assert.ok(nav.includes('href="#agent-chat"'));
  assert.ok(chat.includes('Guide.md#agent-chat-preview'));
  assert.ok(chat.includes('capture-agent-chat'));
  assert.ok(chat.includes('data-lightbox'));
});

test('Workspace keeps both row-spacing captures visible in one comparison figure', () => {
  const start = html.indexOf('id="workspace"');
  const end = html.indexOf('id="capabilities-title"');
  assert.ok(start >= 0 && end > start);
  const workspace = html.slice(start, end);
  assert.ok(workspace.includes('<figure class="density-comparison"'));
  assert.ok(!workspace.includes('<details'));
  assert.ok(workspace.includes('capture-density-compact'));
  assert.ok(workspace.includes('capture-density-comfortable'));
  assert.ok(workspace.includes('Enlarge workspace screenshot'));
});
