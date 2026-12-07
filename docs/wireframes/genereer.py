#!/usr/bin/env python3
"""Genereert alle wireframes in deze map: python3 docs/wireframes/genereer.py"""
import os
from xml.sax.saxutils import escape

OUT = os.path.dirname(os.path.abspath(__file__))

LIGHT = dict(
    bg='#f6f7f4', surface='#ffffff', sunken='#eef0ea', text='#151a12', muted='#5f6758',
    border='#dfe3d8', primary='#151a12', on_primary='#ffffff', lime='#bef264',
    accent_bg='#ecf7d4', accent_text='#3f6212', warn_bg='#fdf1d8', warn_text='#8a4b08',
    danger='#b42318', danger_bg='#fdecea', neutral_bg='#eef0ea', neutral_text='#4b5345',
    ph='#e7eae1', toast_bg='#151a12', toast_text='#ffffff', scrim='#0d0f0b',
)
DARK = dict(
    bg='#0d0f0b', surface='#171a14', sunken='#20241c', text='#eef2e8', muted='#959e8d',
    border='#2c3226', primary='#bef264', on_primary='#0d0f0b', lime='#bef264',
    accent_bg='#2a3a12', accent_text='#c9f27e', warn_bg='#3a2a0a', warn_text='#fbbf24',
    danger='#f87171', danger_bg='#3a1414', neutral_bg='#262b21', neutral_text='#b5bdae',
    ph='#262b21', toast_bg='#eef2e8', toast_text='#0d0f0b', scrim='#000000',
)

# Lijnpictogrammen op een raster van 24 x 24.
ICONS = {
    'glass': '<path d="M6 4h12l-1.5 15a2 2 0 0 1-2 1.8h-5a2 2 0 0 1-2-1.8z"/><path d="M6.5 9h11"/>',
    'beer': '<path d="M6 5h10v14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2z"/><path d="M16 9h2a2 2 0 0 1 2 2v3a2 2 0 0 1-2 2h-2"/><path d="M9 9v8M13 9v8"/>',
    'wine': '<path d="M8 3h8v5a4 4 0 0 1-8 0z"/><path d="M12 12v8M8 21h8"/>',
    'snack': '<circle cx="9" cy="10" r="4"/><circle cx="15.5" cy="14" r="4"/><path d="M5 20h14"/>',
    'receipt': '<path d="M6 3h12v18l-3-2-3 2-3-2-3 2z"/><path d="M9 8h6M9 12h6M9 16h3"/>',
    'user': '<circle cx="12" cy="8" r="4"/><path d="M4 21a8 8 0 0 1 16 0"/>',
    'users': '<circle cx="9" cy="8" r="3.5"/><path d="M3 20a6 6 0 0 1 12 0"/><path d="M16 4.6a3.5 3.5 0 0 1 0 6.8M18 20a6 6 0 0 0-2.5-4.9"/>',
    'dots': '<circle cx="5" cy="12" r="1.2"/><circle cx="12" cy="12" r="1.2"/><circle cx="19" cy="12" r="1.2"/>',
    'kanban': '<rect x="3.5" y="4" width="5" height="16" rx="1.5"/><rect x="9.5" y="4" width="5" height="10" rx="1.5"/><rect x="15.5" y="4" width="5" height="13" rx="1.5"/>',
    'plus': '<path d="M12 5v14M5 12h14"/>',
    'minus': '<path d="M5 12h14"/>',
    'plus-circle': '<circle cx="12" cy="12" r="9"/><path d="M12 8v8M8 12h8"/>',
    'box': '<path d="M3.5 7.5 12 3.5l8.5 4v9L12 20.5l-8.5-4z"/><path d="m3.5 7.5 8.5 4 8.5-4M12 11.5v9"/>',
    'check': '<path d="m5 12.5 4.5 4.5L19 7.5"/>',
    'chevron-right': '<path d="m9.5 6 6 6-6 6"/>',
    'chevron-left': '<path d="m14.5 6-6 6 6 6"/>',
    'search': '<circle cx="11" cy="11" r="6.5"/><path d="m20 20-4.4-4.4"/>',
    'x': '<path d="M6 6l12 12M18 6 6 18"/>',
    'image': '<rect x="3.5" y="5" width="17" height="14" rx="2.5"/><circle cx="9" cy="10" r="1.6"/><path d="m20.5 15.5-4.5-4.5-8.5 8"/>',
    'clock': '<circle cx="12" cy="12" r="8.5"/><path d="M12 7.5V12l3 2"/>',
    'alert': '<circle cx="12" cy="12" r="8.5"/><path d="M12 7.5v5.5M12 16.2v.3"/>',
    'calendar': '<rect x="4" y="5.5" width="16" height="15" rx="2.5"/><path d="M4 10h16M9 3.5v4M15 3.5v4"/>',
    'tag': '<path d="M3.5 12V4.5a1 1 0 0 1 1-1H12l8.5 8.5-8.5 8.5z"/><circle cx="8" cy="8" r="1.3"/>',
    'logout': '<path d="M14 4h4.5a1.5 1.5 0 0 1 1.5 1.5v13a1.5 1.5 0 0 1-1.5 1.5H14"/><path d="m10 8-4 4 4 4M6 12h10"/>',
    'upload': '<path d="M12 15V4M7.5 8.5 12 4l4.5 4.5M4.5 15v3.5a1.5 1.5 0 0 0 1.5 1.5h12a1.5 1.5 0 0 0 1.5-1.5V15"/>',
    'trash': '<path d="M4.5 7h15M10 11v6M14 11v6M6 7l1 12.5a1.5 1.5 0 0 0 1.5 1.5h7a1.5 1.5 0 0 0 1.5-1.5L18 7M9 7V4.5h6V7"/>',
    'eye': '<path d="M2.5 12S6 5.5 12 5.5 21.5 12 21.5 12 18 18.5 12 18.5 2.5 12 2.5 12z"/><circle cx="12" cy="12" r="3"/>',
    'refresh': '<path d="M19.5 12a7.5 7.5 0 1 1-2.2-5.3M19.5 4.5v4h-4"/>',
    'sun': '<circle cx="12" cy="12" r="4"/><path d="M12 2.5v2M12 19.5v2M2.5 12h2M19.5 12h2M5.3 5.3l1.4 1.4M17.3 17.3l1.4 1.4M5.3 18.7l1.4-1.4M17.3 6.7l1.4-1.4"/>',
}

CAT_ICON = {'Bier': 'beer', 'Wijn': 'wine', 'Fris': 'glass', 'Snacks': 'snack'}


def tw(t, size, w=400):
    return len(t) * size * (0.58 if w >= 600 else 0.54)


class S:
    def __init__(s, name, w, h, th, title):
        s.name, s.w, s.h, s.th, s.title, s.o = name, w, h, th, title, []

    def __getitem__(s, k):
        return s.th[k]

    def add(s, x):
        s.o.append(x)

    def rect(s, x, y, w, h, fill, rx=0, stroke=None, sw=1, op=None):
        a = f'<rect x="{x:.1f}" y="{y:.1f}" width="{w:.1f}" height="{h:.1f}" rx="{rx}" fill="{fill}"'
        if stroke:
            a += f' stroke="{stroke}" stroke-width="{sw}"'
        if op is not None:
            a += f' opacity="{op}"'
        s.add(a + '/>')

    def text(s, x, y, t, size=16, w=400, fill=None, anchor='start'):
        s.add(f'<text x="{x:.1f}" y="{y:.1f}" font-size="{size}" font-weight="{w}" '
              f'fill="{fill or s["text"]}" text-anchor="{anchor}">{escape(t)}</text>')

    def line(s, x1, y1, x2, y2, stroke=None, sw=1):
        s.add(f'<line x1="{x1:.1f}" y1="{y1:.1f}" x2="{x2:.1f}" y2="{y2:.1f}" stroke="{stroke or s["border"]}" stroke-width="{sw}"/>')

    def circle(s, cx, cy, r, fill, stroke=None, sw=1):
        a = f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="{r}" fill="{fill}"'
        if stroke:
            a += f' stroke="{stroke}" stroke-width="{sw}"'
        s.add(a + '/>')

    def icon(s, name, x, y, size=24, color=None):
        k = size / 24
        s.add(f'<g transform="translate({x:.1f} {y:.1f}) scale({k:.3f})" fill="none" stroke="{color or s["text"]}" '
              f'stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">{ICONS[name]}</g>')

    def save(s):
        head = (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {s.w} {s.h}" width="{s.w}" height="{s.h}" '
                f'font-family="Inter, system-ui, -apple-system, \'Segoe UI\', Roboto, sans-serif">\n'
                f'<title>{escape(s.title)}</title>\n'
                f'<rect width="{s.w}" height="{s.h}" fill="{s["bg"]}"/>\n')
        with open(os.path.join(OUT, s.name + '.svg'), 'w', encoding='utf-8') as f:
            f.write(head + '\n'.join(s.o) + '\n</svg>\n')


# ---------- onderdelen ----------

def logo(s, x, y, big=False):
    if big:
        s.rect(x - 36, y, 72, 72, s['lime'], rx=20)
        s.text(x, y + 50, 't', 44, 800, '#0d0f0b', 'middle')
        return
    s.rect(x, y, 28, 28, s['lime'], rx=8)
    s.text(x + 14, y + 20, 't', 18, 800, '#0d0f0b', 'middle')
    s.text(x + 36, y + 21, 'tapp', 20, 700)


def avatar(s, cx, cy, initial, r=16, fill=None):
    s.circle(cx, cy, r, fill or s['sunken'])
    s.text(cx, cy + r * 0.32, initial, round(r * 0.8), 600, s['text'], 'middle')


def appbar(s, back=None, initial='S'):
    s.rect(0, 0, s.w, 56, s['surface'])
    s.line(0, 56, s.w, 56)
    if back:
        s.icon('chevron-left', 10, 16, 24)
        s.text(38, 34, back, 16, 500)
    else:
        logo(s, 16, 14)
    if initial:
        avatar(s, s.w - 32, 28, initial)


GUEST_TABS = [('glass', 'Menu'), ('receipt', 'Bestellingen'), ('user', 'Account')]
STAFF_TABS = [('kanban', 'Bestellingen'), ('plus-circle', 'Bestellen'), ('box', 'Voorraad'), ('dots', 'Meer')]
GUEST_LINKS = ['Menu', 'Mijn bestellingen']
ADMIN_LINKS = ['Bestellingen', 'Bestellen', 'Voorraad', 'Producten', 'Events', 'Gebruikers']


def tabbar(s, tabs, active):
    y = s.h - 64
    s.rect(0, y, s.w, 64, s['surface'])
    s.line(0, y, s.w, y)
    cw = s.w / len(tabs)
    for i, (ic, label) in enumerate(tabs):
        cx = cw * i + cw / 2
        on = label == active
        if on:
            s.rect(cx - 28, y + 8, 56, 30, s['accent_bg'], rx=15)
        col = s['accent_text'] if on else s['muted']
        s.icon(ic, cx - 11, y + 12, 22, col)
        s.text(cx, y + 54, label, 11, 600 if on else 500, s['text'] if on else s['muted'], 'middle')


def topnav(s, links, active, initial='S', name='sanne', event='Verjaardag Sanne'):
    s.rect(0, 0, s.w, 64, s['surface'])
    s.line(0, 64, s.w, 64)
    logo(s, 32, 18)
    x = 150
    for l in links:
        w = tw(l, 15, 500)
        if l == active:
            s.rect(x - 14, 16, w + 28, 32, s['accent_bg'], rx=16)
            s.text(x, 37, l, 15, 600, s['accent_text'])
        else:
            s.text(x, 37, l, 15, 500, s['muted'])
        x += w + 36
    avatar(s, s.w - 48, 32, initial)
    s.text(s.w - 74, 37, name, 14, 600, anchor='end')
    ex = s.w - 74 - tw(name, 14, 600) - 24
    if event:
        w = tw(event, 13) + 30
        s.rect(ex - w, 18, w, 28, s['sunken'], rx=14)
        s.circle(ex - w + 14, 32, 4, s['lime'] if s.th is DARK else '#65a30d')
        s.text(ex - w + 24, 37, event, 13, 500, s['muted'])
    else:
        w = tw('Geen event', 13) + 24
        s.rect(ex - w, 18, w, 28, s['sunken'], rx=14)
        s.text(ex - w + 12, 37, 'Geen event', 13, 500, s['muted'])


def button(s, x, y, w, label, kind='primary', h=44, icon=None, size=15):
    fill, fg, stroke = {
        'primary': (s['primary'], s['on_primary'], None),
        'secondary': (s['surface'], s['text'], s['border']),
        'danger': (s['surface'], s['danger'], s['danger']),
        'ghost': ('none', s['text'], None),
        'lime': (s['lime'], '#0d0f0b', None),
    }[kind]
    s.rect(x, y, w, h, fill, rx=12, stroke=stroke)
    tx = x + w / 2
    if icon:
        iw = 18 + 8 + tw(label, size, 600)
        s.icon(icon, tx - iw / 2, y + h / 2 - 9, 18, fg)
        s.text(tx - iw / 2 + 26, y + h / 2 + size * 0.35, label, size, 600, fg)
    else:
        s.text(tx, y + h / 2 + size * 0.35, label, size, 600, fg, 'middle')


def chip(s, x, y, label, active=False):
    w = tw(label, 14, 600) + 30
    if active:
        s.rect(x, y, w, 36, s['primary'], rx=18)
        s.text(x + w / 2, y + 23, label, 14, 600, s['on_primary'], 'middle')
    else:
        s.rect(x, y, w, 36, s['surface'], rx=18, stroke=s['border'])
        s.text(x + w / 2, y + 23, label, 14, 500, s['text'], 'middle')
    return w


PILL = {'new': ('accent_bg', 'accent_text'), 'prep': ('warn_bg', 'warn_text'),
        'served': ('neutral_bg', 'neutral_text'), 'cancel': ('danger_bg', 'danger'),
        'neutral': ('neutral_bg', 'neutral_text'), 'low': ('danger_bg', 'danger')}
STATUS = {'Nieuw': 'new', 'In bereiding': 'prep', 'Geserveerd': 'served', 'Geannuleerd': 'cancel'}


def pill(s, x, y, label, kind='neutral', anchor='start'):
    w = tw(label, 12, 600) + 18
    if anchor == 'end':
        x -= w
    bg, fg = PILL[kind]
    s.rect(x, y, w, 22, s[bg], rx=11)
    s.text(x + w / 2, y + 15.5, label, 12, 600, s[fg], 'middle')
    return w


def status_pill(s, x, y, status, anchor='start'):
    return pill(s, x, y, status, STATUS[status], anchor)


def stepper(s, x, y, n, w=104, h=36):
    s.rect(x, y, w, h, s['surface'], rx=h / 2, stroke=s['border'])
    s.icon('minus', x + 8, y + h / 2 - 9, 18, s['text'])
    s.text(x + w / 2, y + h / 2 + 5.5, str(n), 15, 700, anchor='middle')
    s.circle(x + w - h / 2, y + h / 2, h / 2 - 4, s['primary'])
    s.icon('plus', x + w - h / 2 - 8, y + h / 2 - 8, 16, s['on_primary'])


def add_btn(s, cx, cy):
    s.circle(cx, cy, 18, s['primary'])
    s.icon('plus', cx - 9, cy - 9, 18, s['on_primary'])


def photo(s, x, y, w, h, kind='glass', rx=10):
    s.rect(x, y, w, h, s['ph'], rx=rx)
    size = min(w, h) * 0.42
    s.icon(kind, x + w / 2 - size / 2, y + h / 2 - size / 2, size, s['muted'])


def card(s, x, y, w, h, rx=14, fill=None):
    s.rect(x, y, w, h, fill or s['surface'], rx=rx, stroke=s['border'])


def field(s, x, y, w, label, value, ph=False, h=44, icon=None, error=None, right_icon=None, readonly=False):
    s.text(x, y, label, 13, 600)
    by = y + 8
    s.rect(x, by, w, h, s['sunken'] if readonly else s['surface'], rx=10,
           stroke=s['danger'] if error else s['border'], sw=1.5 if error else 1)
    tx = x + 14
    if icon:
        s.icon(icon, x + 12, by + h / 2 - 10, 20, s['muted'])
        tx = x + 42
    s.text(tx, by + h / 2 + 5.5, value, 16, 400, s['muted'] if ph or readonly else s['text'])
    if right_icon:
        s.icon(right_icon, x + w - 34, by + h / 2 - 10, 20, s['muted'])
    if error:
        s.icon('alert', x, by + h + 6, 16, s['danger'])
        s.text(x + 22, by + h + 19, error, 13, 500, s['danger'])
    return by + h


def toggle(s, x, y, on):
    s.rect(x, y, 44, 26, s['primary'] if on else s['border'], rx=13)
    s.circle(x + (31 if on else 13), y + 13, 10, s['on_primary'] if on else s['surface'])


def radio(s, x, y, on):
    s.circle(x, y, 10, s['surface'], s['primary'] if on else s['border'], 2)
    if on:
        s.circle(x, y, 5, s['primary'])


def segmented(s, x, y, w, items, active, h=44, size=14):
    s.rect(x, y, w, h, s['sunken'], rx=12)
    sw = (w - 8) / len(items)
    for i, it in enumerate(items):
        sx = x + 4 + i * sw
        if it == active:
            s.rect(sx, y + 4, sw, h - 8, s['surface'], rx=9, stroke=s['border'])
        s.text(sx + sw / 2, y + h / 2 + 5, it, size, 600 if it == active else 500,
               s['text'] if it == active else s['muted'], 'middle')


def toast(s, x, y, w, msg):
    s.rect(x, y, w, 48, s['toast_bg'], rx=12)
    s.circle(x + 26, y + 24, 11, s['lime'])
    s.icon('check', x + 18, y + 16, 16, '#0d0f0b')
    s.text(x + 46, y + 29, msg, 14, 600, s['toast_text'])


def banner(s, x, y, w, lines, kind='danger', icon='alert'):
    bg, fg = {'danger': ('danger_bg', 'danger'), 'warn': ('warn_bg', 'warn_text'),
              'accent': ('accent_bg', 'accent_text')}[kind]
    h = 20 + 20 * len(lines)
    s.rect(x, y, w, h, s[bg], rx=10)
    s.icon(icon, x + 12, y + 12, 20, s[fg])
    for i, l in enumerate(lines):
        s.text(x + 42, y + 27 + 20 * i, l, 14, 600 if i == 0 else 400, s[fg])
    return y + h


def scrim(s, y=0, op=0.45):
    s.rect(0, y, s.w, s.h - y, s['scrim'], op=op)


def h1(s, x, y, t, sub=None, size=28):
    s.text(x, y, t, size, 700)
    if sub:
        s.text(x, y + 24, sub, 14, 400, s['muted'])


def fab(s, label='Nieuw'):
    w = tw(label, 15, 600) + 58
    x, y = s.w - 16 - w, s.h - 64 - 16 - 52
    s.rect(x, y, w, 52, s['primary'], rx=16)
    s.icon('plus', x + 16, y + 15, 22, s['on_primary'])
    s.text(x + 44, y + 31, label, 15, 600, s['on_primary'])


def table(s, x, y, cols, rows, selected=None, rowh=52):
    w = sum(c[1] for c in cols)
    card(s, x, y, w, 44 + rowh * len(rows), rx=14)
    cx = x
    for label, cw, align in cols:
        tx = cx + 16 if align == 'start' else cx + cw - 16
        s.text(tx, y + 27, label, 12, 600, s['muted'], align)
        cx += cw
    s.line(x, y + 44, x + w, y + 44)
    for r, row in enumerate(rows):
        ry = y + 44 + r * rowh
        if r == selected:
            s.rect(x + 1, ry, w - 2, rowh, s['accent_bg'])
            s.rect(x + 1, ry, 3, rowh, s['accent_text'])
        if r:
            s.line(x, ry, x + w, ry)
        cx = x
        for (label, cw, align), cell in zip(cols, row):
            tx = cx + 16 if align == 'start' else cx + cw - 16
            if callable(cell):
                cell(s, tx, ry + rowh / 2, align)
            elif cell:
                bold = cell.startswith('*')
                s.text(tx, ry + rowh / 2 + 5, cell.lstrip('*'), 14, 600 if bold else 400,
                       s['text'] if bold or cx == x else s['muted'], align)
            cx += cw
    return y + 44 + rowh * len(rows)


def pill_cell(label, kind):
    return lambda s, x, cy, a: pill(s, x, cy - 11, label, kind, 'end' if a == 'end' else 'start')


def section(s, x, y, t):
    s.text(x, y, t, 13, 700, s['muted'])


# ---------- gegevens ----------

PRODUCTS = {
    'Bier': [('Hertog Jan', 'Pils, 30 cl', '€ 3,00', True, False), ('Speciaalbier', 'Tripel, IPA of wit', '€ 4,50', True, True)],
    'Wijn': [('Huiswijn', 'Rood, wit of rosé', '€ 4,00', True, True)],
    'Fris': [('Frisdrank', 'Cola, Fanta of Sprite', '€ 2,50', False, True), ('Spa rood', 'Bruisend water, 25 cl', '€ 2,00', False, False)],
    'Snacks': [('Bitterballen', '8 stuks, met mosterd', '€ 5,50', False, False), ("Nacho's", 'Met kaas en salsa', '€ 6,00', False, False)],
}


def product_row(s, x, y, w, cat, p, state='add'):
    name, desc, price, adult, _ = p
    card(s, x, y, w, 80, rx=14)
    photo(s, x + 12, y + 12, 56, 56, CAT_ICON[cat])
    s.text(x + 80, y + 30, name, 16, 600)
    s.text(x + 80, y + 50, desc, 13, 400, s['muted'])
    s.text(x + 80, y + 69, price, 14, 600)
    if adult:
        pill(s, x + 88 + tw(price, 14, 600), y + 54, '18+', 'neutral')
    if state == 'add':
        add_btn(s, x + w - 32, y + 40)
    elif state == 'blocked':
        s.text(x + w - 14, y + 45, 'Alleen 18+', 12, 500, s['muted'], 'end')
    else:
        stepper(s, x + w - 116, y + 22, state)


def cart_line(s, x, y, w, name, opt, price, n, unavailable=False):
    s.text(x, y + 18, name, 15, 600, s['muted'] if unavailable else s['text'])
    if unavailable:
        s.line(x, y + 13, x + tw(name, 15, 600), y + 13, s['muted'])
        s.text(x, y + 40, 'Niet meer beschikbaar', 13, 600, s['danger'])
        s.text(x + w, y + 40, 'Verwijderen', 13, 600, s['danger'], 'end')
        return
    if opt:
        s.text(x, y + 38, opt, 13, 400, s['muted'])
    s.text(x, y + 58 if opt else y + 40, price, 14, 600)
    stepper(s, x + w - 96, y + 18, n, w=96, h=34)


# ---------- schermen: gast ----------

def menu_mobile(s, adult=True, cart=True):
    appbar(s, initial='S' if adult else 'D')
    h1(s, 16, 96, 'Menu', 'Verjaardag Sanne · max. 10 stuks per keer')
    s.rect(0, 130, s.w, 56, s['bg'])
    x = 16
    for i, c in enumerate(PRODUCTS):
        x += chip(s, x, 140, c, i == 0) + 8
    s.line(0, 186, s.w, 186)
    y = 216
    states = {'Hertog Jan': 2, 'Frisdrank': 1} if adult else {'Spa rood': 1}
    for cat in ['Bier', 'Wijn', 'Fris']:
        s.text(16, y, cat, 18, 700)
        y += 12
        for p in PRODUCTS[cat]:
            st = 'blocked' if p[3] and not adult else states.get(p[0], 'add')
            product_row(s, 16, y, 328, cat, p, st)
            y += 88
        y += 24
    if cart:
        bar_y = s.h - 64 - 68
        s.rect(12, bar_y, 336, 56, s['primary'], rx=16)
        s.circle(42, bar_y + 28, 14, s['lime'] if s.th is LIGHT else '#0d0f0b')
        s.text(42, bar_y + 33, '3' if adult else '1', 14, 700, '#0d0f0b' if s.th is LIGHT else s['lime'], 'middle')
        s.text(66, bar_y + 33, 'Bekijk winkelwagen', 15, 600, s['on_primary'])
        s.text(332, bar_y + 33, '€ 8,50' if adult else '€ 2,00', 15, 700, s['on_primary'], 'end')
    tabbar(s, GUEST_TABS, 'Menu')


def cart_panel(s, x, y, w, error=False, namens=None):
    h = 476 if error else 352
    card(s, x, y, w, h, rx=16)
    ix, iw = x + 24, w - 48
    s.text(ix, y + 38, 'Winkelwagen', 18, 700)
    s.text(ix + iw, y + 38, '3 items', 13, 500, s['muted'], 'end')
    cy = y + 56
    if error:
        cy = banner(s, ix, cy, iw, ['Een product is niet meer', 'beschikbaar. Pas je wagen aan.']) + 8
    cart_line(s, ix, cy, iw, 'Hertog Jan', None, '€ 6,00', 2)
    s.line(ix, cy + 60, ix + iw, cy + 60)
    cart_line(s, ix, cy + 72, iw, 'Frisdrank', 'Cola, met ijs', '€ 2,50', 1)
    cy += 152
    if error:
        s.line(ix, cy - 8, ix + iw, cy - 8)
        cart_line(s, ix, cy, iw, "Nacho's", None, '', 1, unavailable=True)
        cy += 56
    s.line(ix, cy, ix + iw, cy)
    s.text(ix, cy + 32, 'Totaal', 15, 500)
    s.text(ix + iw, cy + 34, '€ 8,50', 20, 700, anchor='end')
    s.text(ix, cy + 56, '3 van max. 10 stuks', 13, 400, s['muted'])
    button(s, ix, cy + 72, iw, 'Bestellen · € 8,50', h=48)


def menu_desktop(s, error=False):
    topnav(s, GUEST_LINKS, 'Menu')
    h1(s, 64, 124, 'Menu', 'Verjaardag Sanne · max. 10 stuks per keer', size=32)
    x = 64
    for i, c in enumerate(PRODUCTS):
        x += chip(s, x, 172, c, i == 0) + 8
    y = 250
    states = {'Hertog Jan': 2, 'Frisdrank': 1}
    for cat, prods in PRODUCTS.items():
        s.text(64, y, cat, 18, 700)
        for i, p in enumerate(prods):
            if error and p[0] == "Nacho's":
                continue
            product_row(s, 64 + i * 408, y + 14, 392, cat, p, states.get(p[0], 'add'))
        y += 126
    cart_panel(s, 896, 104, 320, error)


def gen_menu():
    s = S('02-menu-mobiel', 360, 760, LIGHT, 'Menu, mobiel (gast)')
    menu_mobile(s)
    s.save()
    s = S('02-menu-mobiel-donker', 360, 760, DARK, 'Menu, mobiel, donker (gast onder 18)')
    menu_mobile(s, adult=False)
    s.save()
    s = S('02-menu-desktop', 1280, 800, LIGHT, 'Menu met winkelwagen, desktop (gast)')
    menu_desktop(s)
    s.save()


def gen_cart():
    s = S('03-winkelwagen-mobiel', 360, 760, LIGHT, 'Winkelwagen uitgeklapt, mobiel')
    menu_mobile(s)
    scrim(s)
    s.rect(0, 330, 360, 450, s['surface'], rx=20)
    s.rect(160, 340, 40, 4, s['border'], rx=2)
    s.text(20, 380, 'Winkelwagen', 20, 700)
    s.icon('x', 316, 362, 24, s['muted'])
    cart_line(s, 20, 400, 320, 'Hertog Jan', None, '€ 6,00', 2)
    s.line(20, 462, 340, 462)
    cart_line(s, 20, 474, 320, 'Frisdrank', 'Cola, met ijs', '€ 2,50', 1)
    s.line(20, 556, 340, 556)
    s.text(20, 588, 'Totaal', 15, 500)
    s.text(340, 590, '€ 8,50', 20, 700, anchor='end')
    s.text(20, 612, '3 van max. 10 stuks', 13, 400, s['muted'])
    button(s, 20, 636, 320, 'Bestellen · € 8,50', h=52)
    s.text(180, 724, 'Je bestelling gaat direct naar de bar.', 13, 400, s['muted'], 'middle')
    s.save()
    s = S('03-winkelwagen-desktop', 1280, 800, LIGHT, 'Winkelwagen met foutmelding, desktop')
    menu_desktop(s, error=True)
    s.save()


def options_body(s, x, y, w):
    s.text(x, y, 'Frisdrank', 22, 700)
    s.text(x + w, y, '€ 2,50', 18, 600, anchor='end')
    s.text(x, y + 24, 'Koud uit de koelkast, 33 cl', 14, 400, s['muted'])
    gy = y + 64
    for group, opts, sel in [('Smaak', ['Cola', 'Fanta', 'Sprite'], 'Cola'), ('IJs', ['Met ijs', 'Zonder ijs'], 'Met ijs')]:
        s.text(x, gy, group, 15, 700)
        pill(s, x + w, gy - 15, 'Kies 1', 'neutral', 'end')
        ow = (w - 8 * (len(opts) - 1)) / len(opts)
        for i, o in enumerate(opts):
            ox = x + i * (ow + 8)
            on = o == sel
            s.rect(ox, gy + 12, ow, 48, s['accent_bg'] if on else s['surface'], rx=12,
                   stroke=s['accent_text'] if on else s['border'], sw=2 if on else 1)
            if on:
                s.icon('check', ox + ow / 2 - tw(o, 15, 600) / 2 - 12, gy + 28, 16, s['accent_text'])
            s.text(ox + ow / 2 + (8 if on else 0), gy + 41, o, 15, 600 if on else 500,
                   s['accent_text'] if on else s['text'], 'middle')
        gy += 92
    s.line(x, gy - 8, x + w, gy - 8)
    stepper(s, x, gy + 12, 1, w=120, h=48)
    button(s, x + 132, gy + 12, w - 132, 'Toevoegen · € 2,50', h=48)
    return gy + 60


def gen_options():
    s = S('04-opties-mobiel', 360, 760, LIGHT, 'Opties kiezen, mobiel')
    menu_mobile(s)
    scrim(s)
    s.rect(0, 140, 360, 640, s['surface'], rx=20)
    s.rect(160, 150, 40, 4, s['border'], rx=2)
    photo(s, 20, 168, 320, 140, 'glass', rx=14)
    s.circle(318, 190, 16, s['surface'])
    s.icon('x', 308, 180, 20)
    end = options_body(s, 20, 344, 320)
    s.text(180, end + 36, 'Max. 10 stuks per bestelling', 12, 400, s['muted'], 'middle')
    s.save()
    s = S('04-opties-desktop', 1280, 800, LIGHT, 'Opties kiezen als dialoog, desktop')
    menu_desktop(s)
    scrim(s)
    s.rect(380, 104, 520, 572, s['surface'], rx=20)
    photo(s, 380, 104, 520, 180, 'glass', rx=20)
    s.rect(380, 264, 520, 20, s['ph'])
    s.circle(868, 136, 18, s['surface'])
    s.icon('x', 856, 124, 24)
    options_body(s, 412, 324, 456)
    s.save()


ORDERS_ACTIVE = [
    ('#14', '21:42', 'Nieuw', ['2× Hertog Jan', '1× Frisdrank · Cola, met ijs'], '€ 8,50'),
    ('#12', '21:31', 'In bereiding', ['2× Bitterballen'], '€ 11,00'),
]
ORDERS_DONE = [('#9', '20:58', '1× Huiswijn · rood', 'Geserveerd', '€ 4,00'),
               ('#7', '20:31', "1× Nacho's", 'Geannuleerd', '€ 6,00'),
               ('#4', '19:52', '2× Spa rood', 'Geserveerd', '€ 4,00')]


def order_card(s, x, y, w, o):
    num, time, status, lines, total = o
    h = 152 + 22 * len(lines)
    card(s, x, y, w, h)
    s.text(x + 16, y + 32, num, 20, 700)
    s.text(x + 24 + tw(num, 20, 700), y + 32, time, 14, 400, s['muted'])
    status_pill(s, x + w - 16, y + 15, status, 'end')
    steps = ['Nieuw', 'In bereiding', 'Geserveerd']
    cur = steps.index(status)
    xs = [x + 24, x + w / 2, x + w - 24]
    s.line(xs[0], y + 62, xs[2], y + 62, s['border'], 3)
    s.line(xs[0], y + 62, xs[cur], y + 62, s['accent_text'], 3)
    for i, (sx, lbl) in enumerate(zip(xs, steps)):
        if i <= cur:
            s.circle(sx, y + 62, 8, s['accent_text'])
            s.icon('check', sx - 6, y + 56, 12, s['surface'])
        else:
            s.circle(sx, y + 62, 7, s['surface'], s['border'], 2)
        s.text(sx, y + 88, lbl, 12, 600 if i == cur else 400, s['text'] if i <= cur else s['muted'],
               ['start', 'middle', 'end'][i])
    s.line(x + 16, y + 102, x + w - 16, y + 102)
    for i, l in enumerate(lines):
        s.text(x + 16, y + 126 + 22 * i, l, 14)
    s.text(x + 16, y + h - 14, 'Totaal', 14, 500, s['muted'])
    s.text(x + w - 16, y + h - 14, total, 15, 700, anchor='end')
    return y + h


def my_orders_mobile(s):
    appbar(s)
    toast(s, 16, 68, 328, 'Bestelling #14 geplaatst')
    h1(s, 16, 154, 'Mijn bestellingen', 'Verjaardag Sanne', size=24)
    section(s, 16, 206, 'Actief')
    y = order_card(s, 16, 216, 328, ORDERS_ACTIVE[0]) + 12
    y = order_card(s, 16, y, 328, ORDERS_ACTIVE[1]) + 28
    section(s, 16, y, 'Afgerond')
    num, time, lines, status, total = ORDERS_DONE[0]
    card(s, 16, y + 12, 328, 52, rx=12)
    s.text(32, y + 44, f'{num} · {time}', 15, 600)
    status_pill(s, 236, y + 27, status, 'end')
    s.text(328, y + 44, total, 15, 700, anchor='end')
    tabbar(s, GUEST_TABS, 'Bestellingen')


def gen_my_orders():
    s = S('05-mijn-bestellingen-mobiel', 360, 760, LIGHT, 'Mijn bestellingen, mobiel')
    my_orders_mobile(s)
    s.save()
    s = S('05-mijn-bestellingen-mobiel-donker', 360, 760, DARK, 'Mijn bestellingen, mobiel, donker')
    my_orders_mobile(s)
    s.save()
    s = S('05-mijn-bestellingen-desktop', 1280, 800, LIGHT, 'Mijn bestellingen, desktop')
    topnav(s, GUEST_LINKS, 'Mijn bestellingen')
    toast(s, 460, 80, 360, 'Bestelling #14 geplaatst')
    h1(s, 64, 168, 'Mijn bestellingen', 'Verjaardag Sanne', size=32)
    section(s, 64, 230, 'Actief')
    order_card(s, 64, 242, 560, ORDERS_ACTIVE[0])
    order_card(s, 656, 242, 560, ORDERS_ACTIVE[1])
    section(s, 64, 470, 'Afgerond')
    table(s, 64, 482, [('Bestelling', 160, 'start'), ('Tijd', 140, 'start'), ('Inhoud', 492, 'start'),
                       ('Status', 200, 'start'), ('Totaal', 160, 'end')],
          [['*' + o[0], o[1], o[2], pill_cell(o[3], STATUS[o[3]]), '*' + o[4]] for o in ORDERS_DONE])
    s.save()


def account_body(s, x, y, w):
    card(s, x, y, w, 196)
    avatar(s, x + 44, y + 44, 'S', r=28, fill=s['accent_bg'])
    s.text(x + 84, y + 40, 'sanne', 18, 700)
    s.text(x + 84, y + 60, 'Gast', 14, 400, s['muted'])
    for i, (k, v) in enumerate([('Rol', 'Gast'), ('18+', 'Ja, bevestigd door de beheerder')]):
        ry = y + 96 + i * 48
        s.line(x + 16, ry, x + w - 16, ry)
        s.text(x + 16, ry + 30, k, 14, 500, s['muted'])
        s.text(x + w - 16, ry + 30, v, 14, 600, anchor='end')
    y += 228
    section(s, x, y, 'Weergave')
    segmented(s, x, y + 12, w, ['Systeem', 'Licht', 'Donker'], 'Systeem')
    s.text(x, y + 80, 'Volgt nu de instelling van je apparaat.', 13, 400, s['muted'])
    button(s, x, y + 108, w, 'Uitloggen', 'danger', icon='logout')


def gen_account():
    s = S('06-account-mobiel', 360, 760, LIGHT, 'Account en weergave, mobiel (gast)')
    appbar(s)
    h1(s, 16, 100, 'Account')
    account_body(s, 16, 124, 328)
    tabbar(s, GUEST_TABS, 'Account')
    s.save()
    s = S('06-account-desktop', 1280, 800, LIGHT, 'Account en weergave, desktop (via avatar rechtsboven)')
    topnav(s, GUEST_LINKS, None)
    h1(s, 400, 140, 'Account', size=32)
    account_body(s, 400, 168, 480)
    s.save()


def empty_state(s, cx, y, icon, title, lines, btn=None):
    s.circle(cx, y, 44, s['sunken'])
    s.icon(icon, cx - 20, y - 20, 40, s['muted'])
    s.text(cx, y + 86, title, 22, 700, anchor='middle')
    for i, l in enumerate(lines):
        s.text(cx, y + 114 + 22 * i, l, 15, 400, s['muted'], 'middle')
    if btn:
        button(s, cx - 110, y + 120 + 22 * len(lines), 220, btn, 'secondary')


def gen_no_event():
    s = S('07-geen-event-mobiel', 360, 760, LIGHT, 'Geen event, mobiel (gast)')
    appbar(s)
    empty_state(s, 180, 260, 'calendar', 'Er loopt nu geen event',
                ['Zodra de bar opengaat, kun je hier', 'bestellen. Deze pagina ververst vanzelf.'], 'Mijn bestellingen')
    tabbar(s, GUEST_TABS, 'Menu')
    s.save()
    s = S('07-geen-event-desktop', 1280, 800, LIGHT, 'Geen event, desktop (gast)')
    topnav(s, GUEST_LINKS, 'Menu', event=None)
    empty_state(s, 640, 300, 'calendar', 'Er loopt nu geen event',
                ['Zodra de bar opengaat, kun je hier bestellen.', 'Deze pagina ververst vanzelf.'], 'Mijn bestellingen')
    s.save()


def gen_login():
    s = S('01-inloggen-mobiel', 360, 760, LIGHT, 'Inloggen met foutmelding, mobiel')
    logo(s, 180, 120, big=True)
    s.text(180, 236, 'tapp', 32, 800, anchor='middle')
    s.text(180, 262, 'Log in om te bestellen', 15, 400, s['muted'], 'middle')
    banner(s, 24, 296, 312, ['Gebruikersnaam of wachtwoord', 'klopt niet. Probeer het opnieuw.'])
    field(s, 24, 400, 312, 'Gebruikersnaam', 'sanne')
    field(s, 24, 484, 312, 'Wachtwoord', '••••••••', error='Nog 3 pogingen', right_icon='eye')
    button(s, 24, 590, 312, 'Inloggen', h=52)
    s.text(180, 684, 'Geen account? Vraag het aan de gastheer.', 13, 400, s['muted'], 'middle')
    s.save()
    s = S('01-inloggen-desktop', 1280, 800, LIGHT, 'Inloggen, desktop')
    s.rect(0, 0, 560, 800, '#151a12')
    s.rect(64, 64, 40, 40, LIGHT['lime'], rx=12)
    s.text(84, 92, 't', 26, 800, '#0d0f0b', 'middle')
    s.text(116, 93, 'tapp', 26, 700, '#ffffff')
    s.text(64, 560, 'Bestellen zonder', 44, 700, '#ffffff')
    s.text(64, 614, 'rondlopen.', 44, 700, LIGHT['lime'])
    s.text(64, 660, 'Gasten bestellen zelf, de bar ziet het direct.', 16, 400, '#b5bdae')
    s.text(720, 260, 'Inloggen', 32, 700)
    s.text(720, 290, 'Met de gegevens van de gastheer.', 15, 400, s['muted'])
    field(s, 720, 340, 400, 'Gebruikersnaam', 'sanne')
    field(s, 720, 424, 400, 'Wachtwoord', '••••••••', right_icon='eye')
    button(s, 720, 508, 400, 'Inloggen', h=52)
    s.text(720, 600, 'Na 5 foute pogingen wacht je even voordat je opnieuw kunt.', 13, 400, s['muted'])
    s.save()


# ---------- schermen: medewerker en beheerder ----------

BOARD = {
    'Nieuw': [('#16', 'jeroen', 'zojuist', 'dot'), ('#15', 'sanne', '2 min geleden', None), ('#14', 'pieter', '12 min geleden', 'late')],
    'In bereiding': [('#13', 'anouk', '6 min geleden', None), ('#12', 'sanne', '9 min geleden', None)],
    'Geserveerd': [('#11', 'tim', 'om 21:38', None), ('#10', 'pieter', 'om 21:30', None), ('#9', 'sanne', 'om 21:12', None)],
}


def board_card(s, x, y, w, c):
    num, guest, ago, flag = c
    card(s, x, y, w, 72, rx=12)
    s.text(x + 16, y + 44, num, 22, 700)
    s.text(x + 80, y + 31, guest, 15, 600)
    col = s['warn_text'] if flag == 'late' else s['muted']
    s.icon('clock', x + 80, y + 40, 15, col)
    s.text(x + 100, y + 52, ago, 13, 600 if flag == 'late' else 400, col)
    if flag == 'dot':
        s.circle(x + w - 52, y + 36, 5, s['lime'] if s.th is DARK else '#65a30d')
    s.icon('chevron-right', x + w - 36, y + 24, 24, s['muted'])


def board_desktop(s, empty_new=False):
    topnav(s, ADMIN_LINKS, 'Bestellingen', 'R', 'rocco')
    h1(s, 64, 124, 'Bestellingen', 'Verjaardag Sanne · 23 bestellingen · ververst automatisch', size=32)
    button(s, 996, 98, 220, 'Bestellen namens gast', 'secondary', icon='plus')
    cw = (1152 - 32) / 3
    for i, (st, cards) in enumerate(BOARD.items()):
        if empty_new and st == 'Nieuw':
            cards = []
        cx = 64 + i * (cw + 16)
        s.rect(cx, 180, cw, 596, s['sunken'], rx=16)
        status_pill(s, cx + 16, 196, st)
        s.text(cx + cw - 16, 212, str({'Nieuw': len(cards), 'In bereiding': 2, 'Geserveerd': 18}[st]), 14, 600, s['muted'], 'end')
        for j, c in enumerate(cards):
            board_card(s, cx + 12, 232 + j * 82, cw - 24, c)
        if st == 'Geserveerd':
            s.text(cx + cw / 2, 232 + len(cards) * 82 + 24, 'Toon alle 18', 14, 600, s['accent_text'], 'middle')
        if not cards:
            mx = cx + cw / 2
            s.circle(mx, 330, 32, s['surface'])
            s.icon('check', mx - 14, 316, 28, s['muted'])
            s.text(mx, 396, 'Geen nieuwe bestellingen', 16, 600, anchor='middle')
            s.text(mx, 420, 'Nieuwe bestellingen verschijnen', 13, 400, s['muted'], 'middle')
            s.text(mx, 440, 'hier vanzelf.', 13, 400, s['muted'], 'middle')


def gen_board():
    s = S('08-bord-mobiel', 360, 760, LIGHT, 'Bestellingenbord, mobiel (medewerker)')
    appbar(s, initial='R')
    h1(s, 16, 100, 'Bestellingen', 'Verjaardag Sanne · ververst automatisch')
    x = 16
    for st, n in [('Nieuw', 3), ('In bereiding', 2), ('Geserveerd', 18)]:
        on = st == 'Nieuw'
        w = len(st) * 14 * 0.5
        s.text(x, 168, st, 14, 600 if on else 500, s['text'] if on else s['muted'])
        bw = tw(str(n), 12, 600) + 14
        s.rect(x + w + 6, 153, bw, 20, s['accent_bg'] if on else s['sunken'], rx=10)
        s.text(x + w + 6 + bw / 2, 167, str(n), 12, 600, s['accent_text'] if on else s['muted'], 'middle')
        if on:
            s.rect(x, 182, w + 6 + bw, 3, s['text'], rx=1.5)
        x += w + bw + 22
    s.line(0, 185, 360, 185)
    for j, c in enumerate(BOARD['Nieuw']):
        board_card(s, 16, 202 + j * 82, 328, c)
    s.text(180, 470, 'Tik op een bestelling voor details en status.', 13, 400, s['muted'], 'middle')
    tabbar(s, STAFF_TABS, 'Bestellingen')
    s.save()
    s = S('08-bord-desktop', 1280, 800, LIGHT, 'Bestellingenbord, desktop (medewerker)')
    board_desktop(s)
    s.save()
    s = S('08-bord-desktop-donker', 1280, 800, DARK, 'Bestellingenbord met lege kolom, desktop, donker')
    board_desktop(s, empty_new=True)
    s.save()


DETAIL_LINES = [('2× Hertog Jan', None, '€ 6,00'), ('1× Frisdrank', 'Cola, met ijs', '€ 2,50'), ('2× Bitterballen', None, '€ 11,00')]


def detail_body(s, x, y, w):
    s.text(x, y, '#14', 32, 700)
    status_pill(s, x + 72, y - 22, 'Nieuw')
    s.text(x, y + 28, 'pieter · 21:32 · 12 min geleden', 14, 400, s['warn_text'])
    s.icon('user', x, y + 42, 16, s['muted'])
    s.text(x + 22, y + 55, 'Geplaatst door rocco namens pieter', 13, 400, s['muted'])
    cy = y + 80
    h = 40 + sum(56 if o else 40 for _, o, _ in DETAIL_LINES) + 48
    card(s, x, cy, w, h)
    ly = cy + 32
    for name, opt, price in DETAIL_LINES:
        s.text(x + 16, ly, name, 15, 600)
        s.text(x + w - 16, ly, price, 15, 500, anchor='end')
        if opt:
            s.text(x + 16, ly + 20, opt, 13, 400, s['muted'])
        ly += 56 if opt else 40
    s.line(x + 16, ly - 14, x + w - 16, ly - 14)
    s.text(x + 16, ly + 18, 'Totaal', 15, 500)
    s.text(x + w - 16, ly + 20, '€ 19,50', 20, 700, anchor='end')
    return cy + h


def gen_detail():
    s = S('09-bestelling-detail-mobiel', 360, 760, LIGHT, 'Bestellingdetail, mobiel (medewerker)')
    appbar(s, back='Bestellingen', initial=None)
    detail_body(s, 16, 112, 328)
    s.rect(0, 616, 360, 144, s['surface'])
    s.line(0, 616, 360, 616)
    button(s, 16, 632, 328, 'Start bereiding', h=52)
    button(s, 16, 696, 328, 'Annuleer bestelling', 'danger')
    s.save()
    s = S('09-bestelling-detail-desktop', 1280, 800, LIGHT, 'Bestellingdetail als paneel, desktop')
    board_desktop(s)
    scrim(s, 65, 0.25)
    s.rect(840, 65, 440, 735, s['surface'])
    s.line(840, 65, 840, 800)
    s.icon('x', 1232, 88, 24, s['muted'])
    detail_body(s, 872, 140, 376)
    s.text(872, 492, 'Volgende stap', 13, 700, s['muted'])
    button(s, 872, 504, 376, 'Start bereiding', h=52)
    button(s, 872, 568, 376, 'Annuleer bestelling', 'danger')
    s.text(872, 640, 'Annuleren vraagt eerst om bevestiging.', 13, 400, s['muted'])
    s.save()


GUESTS = [('anouk', True), ('daan', False), ('jeroen', True), ('pieter', True), ('sanne', True), ('tim', False)]


def guest_list(s, x, y, w, selected=None, n=6):
    card(s, x, y, w, 60 * n)
    for i, (g, adult) in enumerate(GUESTS[:n]):
        ry = y + i * 60
        if g == selected:
            s.rect(x + 1, ry + 1, w - 2, 58, s['accent_bg'], rx=12 if i in (0, n - 1) else 0)
        if i:
            s.line(x + 16, ry, x + w - 16, ry)
        avatar(s, x + 34, ry + 30, g[0].upper())
        s.text(x + 62, ry + 35, g, 15, 600)
        pill(s, x + w - 44, ry + 19, '18+' if adult else 'Onder 18', 'neutral' if adult else 'prep', 'end')
        s.icon('chevron-right', x + w - 36, ry + 18, 24, s['muted'])


def gen_on_behalf():
    s = S('10-bestellen-namens-mobiel', 360, 760, LIGHT, 'Bestellen namens gast: gast kiezen, mobiel')
    appbar(s, initial='R')
    h1(s, 16, 100, 'Bestellen namens', 'Kies eerst de gast, daarna zie je het menu.')
    field(s, 16, 156, 328, '', 'Zoek gast', ph=True, icon='search')
    guest_list(s, 16, 228, 328)
    tabbar(s, STAFF_TABS, 'Bestellen')
    s.save()
    s = S('10-bestellen-namens-desktop', 1280, 800, LIGHT, 'Bestellen namens gast, desktop')
    topnav(s, ADMIN_LINKS, 'Bestellen', 'R', 'rocco')
    h1(s, 64, 124, 'Bestellen namens', size=32)
    field(s, 64, 152, 340, '', 'Zoek gast', ph=True, icon='search')
    guest_list(s, 64, 224, 340, 'sanne')
    banner(s, 436, 104, 780, ['Je bestelt namens sanne (18+)'], 'accent', 'user')
    s.text(1196, 131, 'Andere gast', 14, 600, s['accent_text'], 'end')
    x = 436
    for i, c in enumerate(PRODUCTS):
        x += chip(s, x, 168, c, i == 0) + 8
    y = 240
    for cat in ['Bier', 'Fris']:
        s.text(436, y, cat, 18, 700)
        for i, p in enumerate(PRODUCTS[cat]):
            product_row(s, 436 + i * 398, y + 14, 382, cat, p, 1 if p[0] == 'Frisdrank' else 'add')
        y += 126
    s.rect(436, 712, 780, 64, s['primary'], rx=16)
    s.text(460, 750, '1 item · namens sanne', 15, 600, s['on_primary'])
    s.text(1020, 750, '€ 2,50', 16, 700, s['on_primary'], 'end')
    button(s, 1048, 724, 156, 'Bestellen', 'lime', h=40)
    s.save()


STOCK = [('Hertog Jan', 'fles', 24), ('Tripel', 'fles', 4), ('IPA', 'fles', 11), ('Witbier', 'fles', 9),
         ('Huiswijn rood', 'ml', 2250), ('Cola', 'blik', 3), ('Bitterballen', 'stuk', 64), ("Nacho's", 'portie', 6)]


def gen_stock():
    s = S('11-voorraad-mobiel', 360, 760, LIGHT, 'Voorraad, mobiel (beheerder; medewerker zonder knoppen)')
    appbar(s, initial='R')
    h1(s, 16, 100, 'Voorraad', '8 voorraaditems · 2 bijna op')
    field(s, 16, 132, 328, '', 'Zoek voorraaditem', ph=True, icon='search')
    card(s, 16, 200, 328, 60 * 7)
    for i, (n, u, q) in enumerate(STOCK[:7]):
        ry = 200 + i * 60
        if i:
            s.line(32, ry, 328, ry)
        s.text(32, ry + 27, n, 15, 600)
        s.text(32, ry + 46, u, 13, 400, s['muted'])
        s.text(312, ry + 37, f'{q:,}'.replace(',', '.'), 18, 700, s['danger'] if q <= 5 else s['text'], 'end')
        if q <= 5:
            pill(s, 312 - tw(str(q), 18, 700) - 10, ry + 19, 'Bijna op', 'low', 'end')
    fab(s)
    tabbar(s, STAFF_TABS, 'Voorraad')
    s.save()
    s = S('11-voorraad-desktop', 1280, 800, LIGHT, 'Voorraad met correctie en mutatielog, desktop (beheerder)')
    topnav(s, ADMIN_LINKS, 'Voorraad', 'R', 'rocco')
    h1(s, 64, 124, 'Voorraad', '8 voorraaditems · 2 bijna op', size=32)
    button(s, 1016, 98, 200, 'Nieuw voorraaditem', icon='plus')
    rows = []
    for n, u, q in STOCK:
        qs = f'{q:,}'.replace(',', '.')
        rows.append(['*' + n, u, '*' + qs, pill_cell('Bijna op', 'low') if q <= 5 else (lambda *a: None)])
    table(s, 64, 176, [('Naam', 260, 'start'), ('Eenheid', 160, 'start'), ('Hoeveelheid', 160, 'end'), ('', 140, 'end')], rows, selected=1)
    card(s, 816, 176, 400, 600, rx=16)
    s.text(840, 214, 'Tripel', 20, 700)
    s.text(840, 236, 'Eenheid: fles', 14, 400, s['muted'])
    s.icon('trash', 1170, 196, 22, s['danger'])
    s.text(840, 296, '4', 44, 700, s['danger'])
    pill(s, 880, 274, 'Bijna op', 'low')
    s.line(840, 320, 1192, 320)
    s.text(840, 350, 'Correctie', 15, 700)
    field(s, 840, 380, 120, 'Aantal', '+24')
    field(s, 976, 380, 216, 'Reden', 'Krat gehaald')
    button(s, 840, 448, 352, 'Correctie opslaan')
    s.line(840, 512, 1192, 512)
    s.text(840, 542, 'Mutatielog', 15, 700)
    for i, (d, r, who) in enumerate([('−2', 'Gebroken flessen', 'rocco · 20:45'), ('+12', 'Startvoorraad', 'rocco · 19:30'),
                                     ('−6', 'Telling na vorig event', 'rocco · 14 sep')]):
        ly = 560 + i * 56
        s.rect(840, ly, 352, 48, s['sunken'], rx=10)
        s.text(856, ly + 30, d, 15, 700, s['danger'] if d.startswith('−') else s['accent_text'])
        s.text(904, ly + 22, r, 14, 600)
        s.text(904, ly + 39, who, 12, 400, s['muted'])
    s.save()


PROD_ROWS = [('Hertog Jan', 'Bier', '€ 3,00', True, False), ('Speciaalbier', 'Bier', '€ 4,50', True, False),
             ('Huiswijn', 'Wijn', '€ 4,00', True, False), ('Frisdrank', 'Fris', '€ 2,50', False, False),
             ('Spa rood', 'Fris', '€ 2,00', False, False), ('Bitterballen', 'Snacks', '€ 5,50', False, False),
             ("Nacho's", 'Snacks', '€ 6,00', False, True), ('Glühwein', 'Wijn', '€ 3,50', True, True)]


def gen_products():
    s = S('12-producten-mobiel', 360, 760, LIGHT, 'Producten, mobiel (beheerder)')
    appbar(s, initial='R')
    h1(s, 16, 100, 'Producten', '8 producten · 2 verborgen')
    field(s, 16, 132, 328, '', 'Zoek product', ph=True, icon='search')
    card(s, 16, 200, 328, 64 * 7)
    for i, (n, c, p, a, hid) in enumerate(PROD_ROWS[:7]):
        ry = 200 + i * 64
        if i:
            s.line(32, ry, 328, ry)
        photo(s, 28, ry + 12, 40, 40, CAT_ICON[c], rx=8)
        s.text(80, ry + 29, n, 15, 600, s['muted'] if hid else s['text'])
        s.text(80, ry + 48, f'{c} · {p}', 13, 400, s['muted'])
        px = 302
        if hid:
            px -= pill(s, px, ry + 21, 'Verborgen', 'served', 'end') + 6
        if a:
            pill(s, px, ry + 21, '18+', 'neutral', 'end')
        s.icon('chevron-right', 310, ry + 20, 24, s['muted'])
    fab(s)
    tabbar(s, STAFF_TABS, 'Meer')
    s.save()

    s = S('12-producten-desktop', 1280, 800, LIGHT, 'Producten met formulier, desktop (beheerder)')
    topnav(s, ADMIN_LINKS, 'Producten', 'R', 'rocco')
    h1(s, 64, 124, 'Producten', '8 producten · 2 verborgen', size=32)
    button(s, 524, 98, 220, 'Nieuw product', icon='plus')
    rows = []
    for n, c, p, a, hid in PROD_ROWS:
        rows.append(['*' + n, c, p, pill_cell('18+', 'neutral') if a else '',
                     pill_cell('Verborgen', 'served') if hid else 'Zichtbaar'])
    table(s, 64, 176, [('Naam', 220, 'start'), ('Categorie', 130, 'start'), ('Prijs', 100, 'end'),
                       ('18+', 80, 'start'), ('Menu', 150, 'start')], rows, selected=3)
    card(s, 776, 104, 440, 680, rx=16)
    s.text(800, 142, 'Product wijzigen', 18, 700)
    s.icon('trash', 1170, 124, 22, s['danger'])
    photo(s, 800, 160, 120, 96, 'glass')
    button(s, 936, 186, 160, 'Foto wijzigen', 'secondary', icon='upload', size=14)
    field(s, 800, 286, 392, 'Naam', 'Frisdrank')
    field(s, 800, 370, 188, 'Categorie', 'Fris')
    field(s, 1004, 370, 188, 'Prijs (€)', '2,50')
    for i, (lbl, on) in enumerate([('Alleen 18+', False), ('Verborgen op het menu', False)]):
        ty = 446 + i * 40
        s.text(800, ty + 18, lbl, 15, 500)
        toggle(s, 1148, ty, on)
    s.text(800, 548, 'Optiegroepen', 15, 700)
    s.text(1192, 548, '+ Groep', 14, 600, s['accent_text'], 'end')
    for i, (g, o) in enumerate([('Smaak', 'Cola, Fanta, Sprite'), ('IJs', 'Met ijs, Zonder ijs')]):
        gy = 562 + i * 52
        s.rect(800, gy, 392, 44, s['sunken'], rx=10)
        s.text(816, gy + 27, g, 14, 600)
        s.text(880, gy + 27, o, 14, 400, s['muted'])
        s.icon('chevron-right', 1160, gy + 10, 24, s['muted'])
    s.text(800, 692, 'Voorraadverbruik: per optie (1 blik)', 13, 400, s['muted'])
    button(s, 800, 716, 392, 'Opslaan', h=48)
    s.save()

    s = S('13-product-formulier-mobiel', 360, 760, LIGHT, 'Productformulier, mobiel (beheerder)')
    appbar(s, back='Producten', initial=None)
    s.icon('trash', 320, 16, 24, s['danger'])
    h1(s, 16, 100, 'Frisdrank', size=24)
    photo(s, 16, 120, 96, 80, 'glass')
    button(s, 124, 138, 160, 'Foto wijzigen', 'secondary', icon='upload', size=14)
    field(s, 16, 236, 328, 'Naam', 'Frisdrank')
    s.text(16, 320, 'Beschrijving', 13, 600)
    s.rect(16, 328, 328, 64, s['surface'], rx=10, stroke=s['border'])
    s.text(30, 356, 'Koud uit de koelkast, 33 cl', 16)
    field(s, 16, 420, 156, 'Categorie', 'Fris')
    field(s, 188, 420, 156, 'Prijs (€)', '2,50')
    for i, lbl in enumerate(['Alleen 18+', 'Verborgen op het menu']):
        ty = 492 + i * 40
        s.text(16, ty + 18, lbl, 15, 500)
        toggle(s, 300, ty, False)
    s.text(16, 594, 'Optiegroepen', 15, 700)
    s.text(344, 594, '+ Groep', 14, 600, s['accent_text'], 'end')
    s.rect(16, 606, 328, 72, s['sunken'], rx=12)
    s.text(32, 630, 'Smaak · kies 1', 14, 600)
    x = 32
    for o in ['Cola', 'Fanta', 'Sprite', '+ Optie']:
        w = tw(o, 13, 600) + 20
        s.rect(x, 642, w, 26, s['surface'], rx=13, stroke=s['border'])
        s.text(x + w / 2, 659, o, 13, 600, s['accent_text'] if o.startswith('+') else s['text'], 'middle')
        x += w + 6
    s.rect(0, 696, 360, 64, s['surface'])
    s.line(0, 696, 360, 696)
    button(s, 16, 706, 328, 'Opslaan')
    s.save()


PAST_EVENTS = [('BBQ buren', '14 sep 2026, 16:00', '14 sep, 23:40'), ('Housewarming', '3 mei 2026, 20:00', '4 mei, 02:10'),
               ('Oud en nieuw', '31 dec 2025, 21:00', '1 jan, 03:00'), ('Kerstborrel', '20 dec 2025, 19:00', '21 dec, 01:15')]


def gen_events():
    s = S('14-events-mobiel', 360, 760, LIGHT, 'Events met lopend event, mobiel (beheerder)')
    appbar(s, initial='R')
    h1(s, 16, 100, 'Events', 'Er kan maar één event tegelijk lopen.')
    card(s, 16, 132, 328, 168, rx=16)
    pill(s, 32, 148, 'Loopt', 'new')
    s.text(32, 200, 'Verjaardag Sanne', 22, 700)
    s.text(32, 224, 'Gestart om 19:30 · 23 bestellingen', 14, 400, s['muted'])
    button(s, 32, 240, 296, 'Event stoppen', 'danger')
    section(s, 16, 336, 'Eerdere events')
    card(s, 16, 348, 328, 64 * 4)
    for i, (n, a, b) in enumerate(PAST_EVENTS):
        ry = 348 + i * 64
        if i:
            s.line(32, ry, 328, ry)
        s.text(32, ry + 28, n, 15, 600)
        s.text(32, ry + 47, f'{a} – {b}', 13, 400, s['muted'])
    tabbar(s, STAFF_TABS, 'Meer')
    s.save()
    s = S('14-events-desktop', 1280, 800, LIGHT, 'Events zonder lopend event: starten, desktop (beheerder)')
    topnav(s, ADMIN_LINKS, 'Events', 'R', 'rocco', event=None)
    h1(s, 64, 124, 'Events', 'Er kan maar één event tegelijk lopen.', size=32)
    banner(s, 64, 168, 1152, ['Er loopt nu geen event. Gasten kunnen niet bestellen.'], 'warn')
    card(s, 64, 236, 520, 420, rx=16)
    s.text(88, 276, 'Nieuw event starten', 18, 700)
    field(s, 88, 312, 472, 'Naam', 'Kerstborrel 2026')
    s.text(88, 396, 'Voorraad', 13, 600)
    for i, (t, d, on) in enumerate([('Huidige voorraad meenemen', 'Alles wat er nu staat, telt door.', True),
                                    ('Voorraad op 0 zetten', 'Alle hoeveelheden naar 0, per item gelogd.', False)]):
        oy = 408 + i * 76
        s.rect(88, oy, 472, 64, s['accent_bg'] if on else s['surface'], rx=12,
               stroke=s['accent_text'] if on else s['border'], sw=2 if on else 1)
        radio(s, 112, oy + 32, on)
        s.text(136, oy + 28, t, 15, 600)
        s.text(136, oy + 47, d, 13, 400, s['muted'])
    button(s, 88, 580, 472, 'Event starten', h=48, icon='calendar')
    s.text(616, 260, 'Eerdere events', 18, 700)
    table(s, 616, 276, [('Naam', 220, 'start'), ('Start', 190, 'start'), ('Einde', 190, 'start')],
          [['*' + n, a, b] for n, a, b in PAST_EVENTS])
    s.save()


USERS = [('rocco', 'Beheerder', True, 'jij'), ('lisa', 'Medewerker', True, None), ('anouk', 'Gast', True, None),
         ('daan', 'Gast', False, None), ('jeroen', 'Gast', True, None), ('pieter', 'Gast', True, None),
         ('sanne', 'Gast', True, None), ('tim', 'Gast', False, None)]


def gen_users():
    s = S('15-gebruikers-mobiel', 360, 760, LIGHT, 'Gebruikers, mobiel (beheerder)')
    appbar(s, initial='R')
    h1(s, 16, 100, 'Gebruikers', '8 gebruikers')
    field(s, 16, 132, 328, '', 'Zoek gebruiker', ph=True, icon='search')
    card(s, 16, 200, 328, 60 * 7)
    for i, (n, r, a, me) in enumerate(USERS[:7]):
        ry = 200 + i * 60
        if i:
            s.line(32, ry, 328, ry)
        avatar(s, 50, ry + 30, n[0].upper())
        s.text(78, ry + 27, n + (' (jij)' if me else ''), 15, 600)
        s.text(78, ry + 46, r, 13, 400, s['muted'])
        pill(s, 300, ry + 19, '18+' if a else 'Onder 18', 'neutral' if a else 'prep', 'end')
        s.icon('chevron-right', 304, ry + 18, 24, s['muted'])
    fab(s)
    tabbar(s, STAFF_TABS, 'Meer')
    s.save()
    s = S('15-gebruikers-desktop', 1280, 800, LIGHT, 'Gebruikers met formulier, desktop (beheerder)')
    topnav(s, ADMIN_LINKS, 'Gebruikers', 'R', 'rocco')
    h1(s, 64, 124, 'Gebruikers', '8 gebruikers', size=32)
    button(s, 1016, 98, 200, 'Nieuwe gebruiker', icon='plus')
    table(s, 64, 176, [('Gebruikersnaam', 280, 'start'), ('Rol', 200, 'start'), ('18+', 200, 'start')],
          [['*' + n + (' (jij)' if me else ''), r, pill_cell('18+' if a else 'Onder 18', 'neutral' if a else 'prep')]
           for n, r, a, me in USERS], selected=3)
    card(s, 776, 176, 440, 500, rx=16)
    s.text(800, 214, 'Gebruiker wijzigen', 18, 700)
    field(s, 800, 252, 392, 'Gebruikersnaam', 'daan', readonly=True)
    s.text(800, 336, 'Rol', 13, 600)
    segmented(s, 800, 344, 392, ['Gast', 'Medewerker', 'Beheerder'], 'Gast')
    s.text(800, 426, '18 jaar of ouder', 15, 500)
    s.text(800, 446, 'Bepaalt of daan 18+-producten kan bestellen.', 13, 400, s['muted'])
    toggle(s, 1148, 414, False)
    button(s, 800, 476, 392, 'Opslaan', h=48)
    s.line(800, 548, 1192, 548)
    button(s, 800, 564, 392, 'Gebruiker verwijderen', 'danger', icon='trash')
    s.icon('alert', 800, 620, 16, s['muted'])
    s.text(822, 633, 'Kan niet: daan heeft al bestellingen geplaatst.', 13, 400, s['muted'])
    s.save()


def gen_more():
    s = S('16-meer-mobiel', 360, 760, LIGHT, 'Meer, mobiel (beheerder)')
    appbar(s, initial='R')
    h1(s, 16, 100, 'Meer')
    section(s, 16, 144, 'Beheer')
    card(s, 16, 156, 328, 56 * 3)
    for i, (ic, l) in enumerate([('tag', 'Producten'), ('calendar', 'Events'), ('users', 'Gebruikers')]):
        ry = 156 + i * 56
        if i:
            s.line(56, ry, 328, ry)
        s.icon(ic, 32, ry + 17, 22, s['muted'])
        s.text(66, ry + 34, l, 15, 600)
        s.icon('chevron-right', 308, ry + 16, 24, s['muted'])
    section(s, 16, 360, 'Account')
    card(s, 16, 372, 328, 56 * 3)
    for i, (ic, l, v) in enumerate([('user', 'Account', 'rocco'), ('sun', 'Weergave', 'Systeem'), ('logout', 'Uitloggen', None)]):
        ry = 372 + i * 56
        if i:
            s.line(56, ry, 328, ry)
        col = s['danger'] if ic == 'logout' else s['muted']
        s.icon(ic, 32, ry + 17, 22, col)
        s.text(66, ry + 34, l, 15, 600, s['danger'] if ic == 'logout' else s['text'])
        if v:
            s.text(300, ry + 34, v, 14, 400, s['muted'], 'end')
            s.icon('chevron-right', 308, ry + 16, 24, s['muted'])
    s.text(180, 600, 'Tapp 1.0', 12, 400, s['muted'], 'middle')
    tabbar(s, STAFF_TABS, 'Meer')
    s.save()


if __name__ == '__main__':
    for g in [gen_login, gen_menu, gen_cart, gen_options, gen_my_orders, gen_account, gen_no_event,
              gen_board, gen_detail, gen_on_behalf, gen_stock, gen_products, gen_events, gen_users, gen_more]:
        g()
