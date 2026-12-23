#!/usr/bin/env python3
"""Genereert alle wireframes in deze map: python3 docs/wireframes/genereer.py"""
import os
from xml.sax.saxutils import escape

OUT = os.path.dirname(os.path.abspath(__file__))

# De waarden uit web/src/app.css.
INK, WHITE = '#111111', '#ffffff'
MUTED, STRONG = '#5a5a5a', '#3d3d3d'
PANEL, SUNKEN, GREY = '#f6f6f6', '#f2f2f2', '#eeeeee'
CONTROL, AMBER, ACCENT = '#8a8a8a', '#ef9f27', '#ffe7bf'
DANGER, DANGER_BG, ERROR = '#8f1b12', '#fde3df', '#b42318'
TINT = {'Bier': '#ffe7bf', 'Fris': '#d5eef7', 'Snacks': '#e4efd0', 'Wijn': '#fadce4'}
STATUS_BG = {'Nieuw': '#d5eef7', 'In bereiding': '#ffe7bf', 'Geserveerd': '#eeeeee'}

# Lijnpictogrammen op een raster van 24 x 24, uit web/src/lib/components/icons.ts.
ICONS = {
    'glass': 'M6 4h12l-1.5 15a2 2 0 0 1-2 1.8h-5a2 2 0 0 1-2-1.8zM6.5 9h11',
    'receipt': 'M6 3h12v18l-3-2-3 2-3-2-3 2zM9 8h6M9 12h6M9 16h3',
    'user': 'M8 8a4 4 0 1 0 8 0a4 4 0 1 0 -8 0M4 21a8 8 0 0 1 16 0',
    'users': 'M5.5 8a3.5 3.5 0 1 0 7 0a3.5 3.5 0 1 0 -7 0M3 20a6 6 0 0 1 12 0M16 4.6a3.5 3.5 0 0 1 0 6.8M18 20a6 6 0 0 0-2.5-4.9',
    'dots': 'M3.8 12a1.2 1.2 0 1 0 2.4 0a1.2 1.2 0 1 0 -2.4 0M10.8 12a1.2 1.2 0 1 0 2.4 0a1.2 1.2 0 1 0 -2.4 0M17.8 12a1.2 1.2 0 1 0 2.4 0a1.2 1.2 0 1 0 -2.4 0',
    'kanban': 'M5 4h2a1.5 1.5 0 0 1 1.5 1.5v13a1.5 1.5 0 0 1 -1.5 1.5h-2a1.5 1.5 0 0 1 -1.5 -1.5v-13a1.5 1.5 0 0 1 1.5 -1.5zM11 4h2a1.5 1.5 0 0 1 1.5 1.5v7a1.5 1.5 0 0 1 -1.5 1.5h-2a1.5 1.5 0 0 1 -1.5 -1.5v-7a1.5 1.5 0 0 1 1.5 -1.5zM17 4h2a1.5 1.5 0 0 1 1.5 1.5v10a1.5 1.5 0 0 1 -1.5 1.5h-2a1.5 1.5 0 0 1 -1.5 -1.5v-10a1.5 1.5 0 0 1 1.5 -1.5z',
    'plus-circle': 'M3 12a9 9 0 1 0 18 0a9 9 0 1 0 -18 0M12 8v8M8 12h8',
    'box': 'M3.5 7.5 12 3.5l8.5 4v9L12 20.5l-8.5-4zM3.5 7.5l8.5 4 8.5-4M12 11.5v9',
    'chevron-right': 'm9.5 6 6 6-6 6',
    'chevron-left': 'm14.5 6-6 6 6 6',
    'plus': 'M12 5v14M5 12h14',
    'minus': 'M5 12h14',
    'x': 'M6 6l12 12M18 6 6 18',
    'trash': 'M4 7h16M10 11v6M14 11v6M5.5 7l1 12a2 2 0 0 0 2 2h7a2 2 0 0 0 2-2l1-12M9 7V4.5a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1V7',
    'check': 'M3.5 12a8.5 8.5 0 1 0 17 0a8.5 8.5 0 1 0 -17 0M8.5 12.2l2.4 2.4 4.6-4.8',
    'alert': 'M3.5 12a8.5 8.5 0 1 0 17 0a8.5 8.5 0 1 0 -17 0M12 7.5v5.5M12 16.2v.3',
    'clock': 'M3.5 12a8.5 8.5 0 1 0 17 0a8.5 8.5 0 1 0 -17 0M12 7.5V12l3 2',
    'calendar': 'M6.5 5.5h11a2.5 2.5 0 0 1 2.5 2.5v10a2.5 2.5 0 0 1 -2.5 2.5h-11a2.5 2.5 0 0 1 -2.5 -2.5v-10a2.5 2.5 0 0 1 2.5 -2.5zM4 10h16M9 3.5v4M15 3.5v4',
    'tag': 'M3.5 12V4.5a1 1 0 0 1 1-1H12l8.5 8.5-8.5 8.5zM6.7 8a1.3 1.3 0 1 0 2.6 0a1.3 1.3 0 1 0 -2.6 0',
    'logout': 'M14 4h4.5a1.5 1.5 0 0 1 1.5 1.5v13a1.5 1.5 0 0 1-1.5 1.5H14M10 8l-4 4 4 4M6 12h10',
    'search': 'M4 11a7 7 0 1 0 14 0a7 7 0 1 0 -14 0M20 20l-4-4',
    'eye': 'M2.5 12S6 5.5 12 5.5 21.5 12 21.5 12 18 18.5 12 18.5 2.5 12 2.5 12zM9 12a3 3 0 1 0 6 0a3 3 0 1 0 -6 0',
    'camera': 'M4 8h3.5L9 5.5h6L16.5 8H20v11.5H4zM8.5 13.5a3.5 3.5 0 1 0 7 0a3.5 3.5 0 1 0-7 0',
}

# Tekeningen op een raster van 80 x 100, uit web/src/lib/components/Drink.svelte en StatusGlass.svelte.
TUMBLER = 'M14 24H66L59 90Q58 96 52 96H28Q22 96 21 90Z'
FOAM = ('<g fill="#ffffff" transform="{}"><circle cx="-14" r="9"/><circle cy="-5" r="11"/><circle cx="14" r="9"/>'
        '<rect x="-23" width="46" height="9" rx="4"/><rect x="-20" y="2" width="7" height="20" rx="3.5"/></g>')
DRINKS = {
    'beer': (TUMBLER, '', 24, '#ef9f27',
             '<g fill="#fac775"><circle cx="32" cy="62" r="3"/><circle cx="46" cy="76" r="2.5"/><circle cx="44" cy="50" r="2"/></g>',
             FOAM.format('translate(40 22) scale(1.12)')),
    'tulip': ('M20 22Q12 56 34 66H46Q68 56 60 22Z', 'M40 66V90M24 95H56', 22, '#b4541a',
              '<g fill="#e08b4a"><circle cx="34" cy="46" r="2.5"/><circle cx="46" cy="54" r="2"/></g>',
              FOAM.format('translate(40 20) scale(0.9)')),
    'wine': ('M20 14Q14 58 40 60Q66 58 60 14Z', 'M40 60V92M24 95H56', 30, '#8e1f3b', '', ''),
    'soda': ('M17 16H63L57 90Q56.5 96 51 96H29Q23.5 96 23 90Z', 'M46 34L56 2', 28, '#54260f',
             '<g fill="#c98f6b"><rect x="28" y="32" width="14" height="14" rx="3" transform="rotate(-12 35 39)"/>'
             '<rect x="42" y="44" width="13" height="13" rx="3" transform="rotate(14 48 50)"/></g>', ''),
}
SNACK = ('<g fill="#b4541a" stroke="#111111" stroke-width="3"><circle cx="23" cy="50" r="12"/><circle cx="57" cy="50" r="12"/>'
         '<circle cx="40" cy="44" r="14"/></g><path d="M8 58H72Q71 84 54 94H26Q9 84 8 58Z" fill="#ffffff"/>'
         '<path d="M44 34L54 8M8 58H72Q71 84 54 94H26Q9 84 8 58Z" fill="none" stroke="#111111" stroke-width="3" '
         'stroke-linecap="round" stroke-linejoin="round"/>')
CAT_DRINK = {'Bier': 'beer', 'Fris': 'soda', 'Snacks': 'snack', 'Wijn': 'wine'}
LEVEL = {'Nieuw': 'empty', 'In bereiding': 'half', 'Geserveerd': 'full'}


def tw(t, size, w=600):
    return len(t) * size * (0.57 if w >= 800 else 0.52)


class S:
    def __init__(s, name, w, h, title):
        s.name, s.w, s.h, s.title, s.o, s.clips = name, w, h, title, [], 0

    def add(s, x):
        s.o.append(x)

    def rect(s, x, y, w, h, fill, rx=0, stroke=None, op=None):
        a = f'<rect x="{x:.1f}" y="{y:.1f}" width="{w:.1f}" height="{h:.1f}" rx="{rx}" fill="{fill}"'
        if stroke:
            a += f' stroke="{stroke}" stroke-width="2"'
        if op is not None:
            a += f' opacity="{op}"'
        s.add(a + '/>')

    def text(s, x, y, t, size=16, w=600, fill=INK, anchor='start'):
        if not t:
            return
        s.add(f'<text x="{x:.1f}" y="{y:.1f}" font-size="{size}" font-weight="{w}" '
              f'fill="{fill}" text-anchor="{anchor}">{escape(t)}</text>')

    def rich(s, x, y, *parts):
        """Stukken tekst achter elkaar: (tekst, grootte, gewicht, kleur)."""
        s.add(f'<text x="{x:.1f}" y="{y:.1f}">' + ''.join(
            f'<tspan font-size="{size}" font-weight="{w}" fill="{fill}">{escape(t)}</tspan>'
            for t, size, w, fill in parts) + '</text>')

    def line(s, x1, y, x2, fill=GREY):
        s.rect(x1, y - 1, x2 - x1, 2, fill)

    def circle(s, cx, cy, r, fill):
        s.add(f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="{r}" fill="{fill}"/>')

    def icon(s, name, x, y, size=22, color=INK, sw=2.4):
        s.add(f'<path transform="translate({x:.1f} {y:.1f}) scale({size / 24:.3f})" fill="none" stroke="{color}" '
              f'stroke-width="{sw}" stroke-linecap="round" stroke-linejoin="round" d="{ICONS[name]}"/>')

    def drawing(s, cx, cy, h, body):
        s.add(f'<svg x="{cx - h * 0.4:.1f}" y="{cy - h / 2:.1f}" width="{h * 0.8:.1f}" height="{h}" '
              f'viewBox="0 0 80 100" overflow="visible">{body}</svg>')

    def filled(s, outline, top, color, inner=''):
        s.clips += 1
        return (f'<path d="{outline}" fill="#ffffff"/><clipPath id="c{s.clips}"><path d="{outline}"/></clipPath>'
                f'<g clip-path="url(#c{s.clips})"><rect y="{top}" width="80" height="80" fill="{color}"/>{inner}</g>')

    def drink(s, name, cx, cy, h):
        if name == 'snack':
            return s.drawing(cx, cy, h, SNACK)
        outline, lines, top, color, inner, foam = DRINKS[name]
        s.drawing(cx, cy, h, s.filled(outline, top, color, inner) +
                  f'<path d="{lines}{outline}" fill="none" stroke="#111111" stroke-width="3" '
                  f'stroke-linecap="round" stroke-linejoin="round"/>{foam}')

    def glass(s, level, cx, cy, h):
        body = f'<path d="{TUMBLER}" fill="#ffffff"/>' if level == 'empty' else s.filled(
            TUMBLER, 56 if level == 'half' else 24, AMBER)
        body += f'<path d="{TUMBLER}" fill="none" stroke="#111111" stroke-width="6" stroke-linejoin="round"/>'
        if level == 'full':
            body += ('<path d="M17 30Q6 28 9 18Q14 8 25 12Q30 0 42 3Q53 3 56 12Q69 9 72 20Q73 30 63 30Z" '
                     'fill="#ffffff" stroke="#111111" stroke-width="5"/>')
        s.drawing(cx, cy, h, body)

    def save(s):
        head = (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {s.w} {s.h}" width="{s.w}" height="{s.h}" '
                f'font-family="Nunito, system-ui, -apple-system, \'Segoe UI\', Roboto, sans-serif">\n'
                f'<title>{escape(s.title)}</title>\n'
                f'<rect width="{s.w}" height="{s.h}" fill="{WHITE}"/>\n')
        with open(os.path.join(OUT, s.name + '.svg'), 'w', encoding='utf-8') as f:
            f.write(head + '\n'.join(s.o) + '\n</svg>\n')


# ---------- onderdelen ----------

def logo(s, x, y, h=29):
    """Het logo uit web/src/lib/components/Logo.svelte."""
    s.add(f'<svg x="{x:.1f}" y="{y:.1f}" width="{h * 3.22:.1f}" height="{h}" viewBox="0 0 161 50">'
          '<svg width="48" height="48" viewBox="0 0 32 32"><rect width="32" height="32" rx="7.5" fill="#111111"/>'
          '<g transform="translate(16 16) scale(1.12) translate(-16 -16.5)">'
          '<path fill="#ef9f27" d="M9.5 13H22.5L21 25Q20.85 26.5 19.4 26.5H12.6Q11.15 26.5 11 25Z"/>'
          '<g fill="#fac775"><circle cx="14" cy="21" r="0.9"/><circle cx="17.6" cy="23.4" r="0.7"/><circle cx="17" cy="18.4" r="0.6"/></g>'
          '<g fill="#ffffff"><circle cx="11.6" cy="12.4" r="3"/><circle cx="16" cy="10.6" r="3.8"/><circle cx="20.4" cy="12.4" r="3"/>'
          '<rect x="9.4" y="12" width="13.2" height="2.6" rx="1.2"/><rect x="10.2" y="13" width="2.2" height="4.6" rx="1.1"/></g></g></svg>'
          '<svg x="62" y="8.5" width="99" height="41" viewBox="-3 0 99 41"><g fill="none" stroke="#111111" stroke-width="5" '
          'stroke-linecap="round" stroke-linejoin="round"><path d="M5 3V22Q5 28 11 28M0 11H11M36 10V28M45 10V38M72 10V38"/>'
          '<circle cx="27" cy="19" r="9"/><circle cx="54" cy="19" r="9"/><circle cx="81" cy="19" r="9"/></g></svg></svg>')


def avatar(s, cx, cy, name, r=22, fill=ACCENT):
    s.circle(cx, cy, r, fill)
    s.text(cx, cy + r * 0.28, name[0], round(r * 0.82), 900, anchor='middle')


def topbar(s, right='Verjaardag Sanne'):
    logo(s, 18, 14)
    s.text(s.w - 18, 33, right, 15, 800, anchor='end')


def back_link(s, label):
    s.icon('chevron-left', 12, 69, 22)
    s.text(38, 85, label, 15, 800)


GUEST_TABS = [('glass', 'Menu'), ('receipt', 'Bestellingen'), ('user', 'Account')]
STAFF_TABS = [('kanban', 'Bestellingen'), ('plus-circle', 'Bestellen'), ('box', 'Voorraad'), ('dots', 'Meer')]
GUEST_LINKS = [('Menu', 69), ('Mijn bestellingen', 160)]
ADMIN_LINKS = [('Bestellingen', 124), ('Bestellen', 102), ('Voorraad', 98), ('Producten', 107), ('Events', 78), ('Gebruikers', 111)]


def tabbar(s, tabs, active):
    y = s.h - 68
    s.rect(0, y, s.w, 68, WHITE)
    s.line(0, y + 1, s.w)
    cw = s.w / len(tabs)
    for i, (ic, label) in enumerate(tabs):
        on = label == active
        s.icon(ic, cw * i + cw / 2 - 11, y + 14, 22, INK if on else MUTED, 2.4 if on else 2)
        s.text(cw * i + cw / 2, y + 51, label, 12, 800 if on else 700, INK if on else MUTED, 'middle')


def topnav(s, links, active, name='sanne', event='Verjaardag Sanne'):
    logo(s, 32, 18)
    x = 157
    for label, w in links:
        on = label == active
        if on:
            s.rect(x, 10, w, 44, INK, rx=22)
        s.text(x + w / 2, 37, label, 15, 800, WHITE if on else INK, 'middle')
        x += w + 1
    avatar(s, 1226, 32, name, fill=AMBER)
    s.text(1194, 37, name, 15, 800, anchor='end')
    s.text(1130, 37, event, 15, 600, anchor='end')


def h1(s, title, sub=None, x=18, y=86, size=32):
    s.text(x, y, title, size, 900)
    if sub:
        s.text(x, y + 25, sub, 15 if size > 32 else 14, 600, MUTED)


def h1_desktop(s, title, sub=None):
    h1(s, title, sub, 32, 110, 36)


def h3(s, x, y, t, size=21):
    s.text(x, y, t, size, 900)


KINDS = {'primary': (INK, WHITE), 'amber': (AMBER, INK), 'secondary': (GREY, INK), 'danger': (DANGER_BG, DANGER), 'white': (WHITE, INK)}


def button(s, x, y, w, label, kind='primary', h=54, icon=None, size=17):
    fill, fg = KINDS[kind]
    s.rect(x, y, w, h, fill, rx=18)
    tx = x + w / 2
    if icon:
        left = tx - (30 + tw(label, size, 800)) / 2
        s.icon(icon, left, y + h / 2 - 11, 22, fg)
        s.text(left + 30, y + h / 2 + size * 0.35, label, size, 800, fg)
    else:
        s.text(tx, y + h / 2 + size * 0.35, label, size, 800, fg, 'middle')


def small_button(s, x, y, label, kind='secondary', icon=None, w=None):
    fill, fg = KINDS[kind]
    w = w or tw(label, 15, 800) + (52 if icon else 32)
    s.rect(x, y, w, 44, fill, rx=22)
    if icon:
        s.icon(icon, x + 10, y + 12, 20, fg)
    s.text(x + (36 if icon else w / 2), y + 27.5, label, 15, 800, fg, 'start' if icon else 'middle')
    return w


def chips(s, x, y):
    for label, w in [('Alles', 65), ('Bier', 57), ('Fris', 54), ('Snacks', 77), ('Wijn', 63)]:
        on = label == 'Alles'
        s.rect(x, y, w, 44, INK if on else TINT[label], rx=22)
        s.text(x + w / 2, y + 27.5, label, 15, 800, WHITE if on else INK, 'middle')
        x += w + 6


BADGE = {'neutral': (SUNKEN, INK), 'white': (WHITE, INK), 'danger': (DANGER_BG, DANGER), 'low': (WHITE, DANGER), 'ink': (INK, WHITE)}


def badge(s, x, cy, label, kind='neutral', anchor='start', icon=None):
    w = tw(label, 13, 800) + (34 if icon else 19)
    if anchor == 'end':
        x -= w
    bg, fg = BADGE[kind]
    h = 26 if icon else 22
    s.rect(x, cy - h / 2, w, h, bg, rx=h / 2)
    if icon:
        s.icon(icon, x + 7, cy - 8, 16, fg)
    s.text(x + w / 2 + (9 if icon else 0), cy + 4.5, label, 13, 800, fg, 'middle')
    return w


def round_button(s, cx, cy, icon, fill=INK, fg=WHITE):
    s.circle(cx, cy, 22, fill)
    s.icon(icon, cx - 11, cy - 11, 22, fg, 2.8)


def stepper(s, right, cy, n, minus=GREY, gap=20):
    """Teller waarvan de plus tegen de rechterrand staat; zonder minus als het product opties heeft."""
    round_button(s, right - 22, cy, 'plus')
    s.text(right - 44 - gap / 2 - (0 if minus else 2), cy + 6, str(n), 17, 900, anchor='middle')
    if minus:
        round_button(s, right - 66 - gap, cy, 'minus', minus, INK)


def thumb(s, x, y, size, cat):
    s.rect(x, y, size, size, TINT[cat], rx=round(size * 0.26))
    s.drink(CAT_DRINK[cat], x + size / 2, y + size / 2, round(size * 0.72))


def field(s, x, y, w, label, value='', h=52, icon=None, error=None, right_icon=None, ph=False):
    """Veld met het label op y; geeft de onderkant terug."""
    if label:
        s.text(x, y, label, 14, 800)
    by = y + 11
    s.rect(x + 1, by + 1, w - 2, h - 2, WHITE, rx=16, stroke=ERROR if error else CONTROL)
    if icon:
        s.icon(icon, x + 16, by + 15, 22, MUTED)
    s.text(x + (50 if icon else 18), by + 32, value, 17, 600, MUTED if ph else INK)
    if right_icon:
        s.icon(right_icon, x + w - 36, by + 15, 22, MUTED, 2)
    if error:
        s.icon('alert', x, by + h + 7, 17, ERROR)
        s.text(x + 22, by + h + 20, error, 14, 700, ERROR)
    return by + h


def search(s, x, y, w, placeholder):
    field(s, x, y - 11, w, None, placeholder, icon='search', ph=True)


def switch(s, x, y, label, right, on=False, hint=None):
    s.text(x, y + 23 - (6 if hint else 0), label, 17, 800)
    if hint:
        s.text(x, y + 36, hint, 14, 600, MUTED)
    s.rect(right - 60, y, 60, 34, INK if on else CONTROL, rx=17)
    s.circle(right - (17 if on else 43), y + 17, 13, WHITE)


def segmented(s, x, y, w, items):
    sw = (w - 8 * (len(items) - 1)) / len(items)
    for i, it in enumerate(items):
        s.rect(x + i * (sw + 8), y, sw, 50, GREY if i else INK, rx=16)
        s.text(x + i * (sw + 8) + sw / 2, y + 30, it, 15, 800, INK if i else WHITE, 'middle')


def alert(s, x, y, w, lines, kind='danger', icon='alert'):
    bg, fg = {'danger': (DANGER_BG, DANGER), 'warn': (ACCENT, INK), 'ok': ('#e4efd0', '#1f4d12')}[kind]
    h = 24 + 21 * len(lines)
    s.rect(x, y, w, h, bg, rx=16)
    s.icon(icon, x + 14, y + h / 2 - 11, 22, fg, 2)
    for i, l in enumerate(lines):
        s.text(x + 46, y + 27 + 21 * i, l, 15, 800, fg)
    return y + h


def scrim(s):
    s.rect(0, 0, s.w, s.h, INK, op=0.5)


def close(s, cx, cy, fill=WHITE):
    round_button(s, cx, cy, 'x', fill, INK)


def progress(s, x, y, w, status):
    """Drie glazen; het huidige staat groter op een wit vlak."""
    cw = w / 3
    for i, (label, level) in enumerate(LEVEL.items()):
        cx, on = x + cw * i + cw / 2, label == status
        if on:
            s.rect(cx - 34, y, 68, 62, WHITE, rx=20)
        s.glass(level, cx, y + (34 if on else 32), 40 if on else 34)
        s.text(cx, y + 81, label, 14, 900 if on else 700, INK if on else STRONG, 'middle')


def chevron(s, x, cy):
    s.icon('chevron-right', x, cy - 11, 22)


def empty_panel(s, x, y, w, h, size):
    s.rect(x, y, w, h, ACCENT, rx=32)
    cx, k = x + w / 2, size / 32
    cy = y + h / 2 - (90 if s.w < 700 else 50)
    s.glass('empty', cx, cy, round(112 * k))
    s.glass('empty', cx - 98 * k, cy + 18 * k, round(74 * k))
    s.glass('empty', cx + 98 * k, cy + 18 * k, round(74 * k))
    return cx, cy + 118 * k


# ---------- gegevens ----------

# Naam, omschrijving, prijs, 18+, opties
PRODUCTS = {
    'Bier': [('Hertog Jan', 'Pils, 30 cl', '€ 3,00', True, False), ('Speciaalbier', 'Tripel, IPA of wit', '€ 4,50', True, True)],
    'Fris': [('Frisdrank', 'Koud uit de koelkast', '€ 2,50', False, True), ('Spa rood', 'Bruisend water, 25 cl', '€ 2,00', False, False)],
    'Snacks': [('Bitterballen', '8 stuks, met mosterd', '€ 5,50', False, False), ("Nacho's", 'Met kaas en salsa', '€ 6,00', False, False)],
    'Wijn': [('Huiswijn', 'Rood, wit of rosé', '€ 4,00', True, True)],
}


def product_row(s, x, y, w, cat, p, n=0, image=72, blocked=False):
    name, desc, price, adult, options = p
    s.rect(x, y, w, 112, TINT[cat], rx=22)
    s.drink(CAT_DRINK[cat], x + image / 2, y + 56, 68 if image < 100 else 80)
    tx = x + image + 14
    s.text(tx, y + 39, name, 17, 800)
    s.text(tx, y + 59, desc, 14, 600, STRONG)
    s.text(tx, y + 83, price, 15, 800)
    if adult:
        badge(s, tx + 52, y + 78, '18+', 'white')
    if blocked and adult:
        s.text(x + w - 12, y + 61, 'Alleen 18+', 14, 800, STRONG, 'end')
    elif n:
        stepper(s, x + w - 12, y + 56, n, None if options else WHITE, 18)
    else:
        round_button(s, x + w - 34, y + 56, 'plus')


def cart_line(s, x, y, w, cat, name, opt, price, n):
    thumb(s, x, y, 62, cat)
    s.text(x + 74, y + (19 if opt else 25), name, 17, 800)
    if opt:
        s.text(x + 74, y + 37, opt, 14, 600, MUTED)
    s.text(x + 74, y + (56 if opt else 47), price, 15, 700)
    stepper(s, x + w, y + 31, n, gap=30)
    s.line(x, y + 75, x + w)


def cart_body(s, x, y, w, error=False):
    cart_line(s, x, y, w, 'Bier', 'Hertog Jan', None, '€ 6,00', 2)
    cart_line(s, x, y + 89, w, 'Fris', 'Frisdrank', 'Cola, Met ijs', '€ 2,50', 1)
    y += 178
    if error:
        s.rect(x, y, 62, 62, GREY, rx=16)
        s.glass('empty', x + 31, y + 31, 44)
        s.text(x + 74, y + 27, "Nacho's", 17, 800)
        s.rect(x + 74, y + 20, 62, 2, INK)
        s.text(x + 74, y + 46, 'Niet meer', 14, 700, DANGER)
        s.text(x + 74, y + 63, 'beschikbaar', 14, 700, DANGER)
        small_button(s, x + w - 116, y + 9, 'Verwijderen', w=116)
        s.line(x, y + 75, x + w)
        y += 89
    s.text(x, y + 26, 'Totaal', 18, 800)
    s.text(x + w, y + 27, '€ 8,50', 24, 900, anchor='end')
    s.text(x, y + 52, ('4' if error else '3') + ' van max. 10 stuks', 14, 600, MUTED)
    y += 68
    if error:
        y = alert(s, x, y, w, ['Een product is niet meer', 'beschikbaar. Pas je wagen aan.']) + 12
    button(s, x, y, w, 'Bestellen · € 8,50', 'amber')
    s.text(x + w / 2, y + 80, 'Je bestelling gaat direct naar de bar.', 14, 600, MUTED, 'middle')


# ---------- schermen: gast ----------

def gen_login():
    s = S('01-inloggen-mobiel', 360, 760, 'Inloggen met foutmelding, mobiel')
    s.rect(0, -40, 360, 340, ACCENT, rx=32)
    logo(s, 73, 28, 65)
    s.text(180, 122, 'Tap. Pour. Cheers.', 18, 800, anchor='middle')
    for name, cx, h in [('wine', 42, 88), ('beer', 135, 112), ('soda', 228, 92), ('tulip', 314, 100)]:
        s.drink(name, cx, 274 - h / 2, h)
    alert(s, 24, 336, 312, ['Gebruikersnaam of wachtwoord', 'klopt niet. Probeer het opnieuw.'])
    field(s, 24, 430, 312, 'Gebruikersnaam', 'sanne')
    field(s, 24, 524, 312, 'Wachtwoord', '••••••••', error='Controleer je wachtwoord', right_icon='eye')
    button(s, 24, 635, 312, 'Inloggen')
    s.text(180, 719, 'Geen account? Vraag het aan de gastheer.', 14, 600, MUTED, 'middle')
    s.save()
    s = S('01-inloggen-desktop', 1280, 800, 'Inloggen, desktop')
    s.rect(-40, 0, 722, 800, ACCENT, rx=40)
    logo(s, 180, 186, 100)
    s.text(341, 323, 'Tap. Pour. Cheers.', 24, 800, anchor='middle')
    for name, cx, h in [('wine', 98, 158), ('beer', 261, 196), ('soda', 424, 166), ('tulip', 577, 176)]:
        s.drink(name, cx, 612 - h / 2, h)
    field(s, 790, 270, 380, 'Gebruikersnaam')
    field(s, 790, 365, 380, 'Wachtwoord', right_icon='eye')
    button(s, 790, 452, 380, 'Inloggen')
    s.text(980, 539, 'Geen account? Vraag het aan de gastheer.', 14, 600, MUTED, 'middle')
    s.save()


def cart_bar(s, x, y, w, n, label, total):
    s.rect(0 if s.w < 700 else x, y - 10, s.w if s.w < 700 else w, 90, WHITE)
    s.rect(x, y, w, 54, AMBER, rx=18)
    s.circle(x + 32, y + 27, 14, INK)
    s.text(x + 32, y + 32.5, str(n), 16, 800, WHITE, 'middle')
    s.text(x + 58, y + 32.5, label, 16, 800)
    s.text(x + w - 18, y + 32.5, total, 16, 800, anchor='end')


def menu_rows(s, y, cart, blocked=False):
    for cat in ['Bier', 'Fris']:
        h3(s, 18, y, cat)
        for i, p in enumerate(PRODUCTS[cat]):
            product_row(s, 18, y + 15 + i * 122, 324, cat, p, cart.get(p[0], 0), blocked=blocked)
        y += 287


def menu_mobile(s, name='sanne', cart=True):
    topbar(s)
    h1(s, f'Proost, {name}')
    chips(s, 18, 105)
    menu_rows(s, 188, {'Hertog Jan': 2, 'Frisdrank': 1} if cart else {}, not cart)
    if cart:
        cart_bar(s, 18, 628, 324, 3, 'Bekijk winkelwagen', '€ 8,50')
    tabbar(s, GUEST_TABS, 'Menu')


def menu_grid(s, x, y, w, cart, skip=()):
    for cat, products in PRODUCTS.items():
        h3(s, x, y, cat)
        for i, p in enumerate([p for p in products if p[0] not in skip]):
            product_row(s, x + i * (w + 12), y + 15, w, cat, p, cart.get(p[0], 0), 104)
        y += 165


def menu_desktop(s, error=False):
    topnav(s, GUEST_LINKS, 'Menu')
    h1_desktop(s, 'Proost, sanne')
    chips(s, 32, 136)
    menu_grid(s, 32, 218, 414, {'Hertog Jan': 2, 'Frisdrank': 1}, ["Nacho's"] if error else [])
    s.rect(910, 88, 337, 598 if error else 432, WHITE, rx=28, stroke=GREY)
    s.text(929, 129, 'Winkelwagen', 27, 900)
    s.text(1228, 127, '4 items' if error else '3 items', 15, 700, anchor='end')
    cart_body(s, 929, 153, 299, error)


def gen_menu():
    s = S('02-menu-mobiel', 360, 760, 'Menu, mobiel (gast)')
    menu_mobile(s)
    s.save()
    s = S('02-menu-mobiel-onder-18', 360, 760, 'Menu, mobiel (gast onder 18)')
    menu_mobile(s, 'daan', cart=False)
    s.save()
    s = S('02-menu-desktop', 1280, 800, 'Menu met winkelwagen, desktop (gast)')
    menu_desktop(s)
    s.save()


def gen_cart():
    s = S('03-winkelwagen-mobiel', 360, 760, 'Winkelwagen uitgeklapt, mobiel')
    menu_mobile(s)
    scrim(s)
    s.rect(0, 315, 360, 485, WHITE, rx=28)
    s.text(20, 366, 'Winkelwagen', 27, 900)
    close(s, 318, 357, GREY)
    cart_body(s, 20, 395, 320)
    s.save()
    s = S('03-winkelwagen-desktop', 1280, 800, 'Winkelwagen met foutmelding, desktop')
    menu_desktop(s, error=True)
    s.save()


def options_body(s, x, y, w, picture_h):
    """Tekening tegen de bovenrand, daaronder de keuzes; x en w zijn de inhoud, de rand is 20."""
    s.rect(x - 20, y, w + 40, picture_h + 30, TINT['Fris'], rx=28)
    s.rect(x - 20, y + picture_h, w + 40, 40, WHITE)
    s.drink('soda', x + w / 2, y + picture_h / 2, 200)
    close(s, x + w - 18, y + 38)
    y += picture_h
    s.text(x, y + 45, 'Frisdrank', 27, 900)
    s.text(x + w, y + 45, '€ 2,50', 18, 900, anchor='end')
    s.text(x, y + 70, 'Koud uit de koelkast', 15, 600, MUTED)
    for group, opts in [('Smaak', ['Cola', 'Fanta', 'Sprite']), ('IJs', ['Met ijs', 'Zonder ijs'])]:
        s.text(x, y + 110, group, 16, 800)
        badge(s, x + tw(group, 16, 800) + 14, y + 105, 'Kies 1')
        ow = (w - 8 * (len(opts) - 1)) / len(opts)
        for i, o in enumerate(opts):
            ox = x + i * (ow + 8)
            s.rect(ox, y + 124, ow, 50, GREY if i else INK, rx=16)
            up = 11 if o == 'Sprite' else 0
            s.text(ox + ow / 2, y + 155 - up, o, 16, 800, INK if i else WHITE, 'middle')
            if up:
                badge(s, ox + ow / 2 - 17, y + 160, 'Op', 'danger')
        y += 98
    round_button(s, x + 22, y + 117, 'minus', PANEL, CONTROL)
    s.text(x + 61, y + 123, '1', 17, 900, anchor='middle')
    round_button(s, x + 100, y + 117, 'plus')
    button(s, x + 136, y + 90, w - 136, 'Toevoegen · € 2,50', size=17 if w > 400 else 16)
    s.text(x + w / 2, y + 170, 'Max. 10 stuks per bestelling', 14, 600, MUTED, 'middle')


def gen_options():
    s = S('04-opties-mobiel', 360, 760, 'Opties kiezen, mobiel')
    menu_mobile(s)
    scrim(s)
    s.rect(0, 90, 360, 710, WHITE, rx=28)
    options_body(s, 20, 90, 320, 270)
    s.save()
    s = S('04-opties-desktop', 1280, 800, 'Opties kiezen als dialoog, desktop')
    menu_desktop(s)
    scrim(s)
    s.rect(410, 64, 460, 672, WHITE, rx=28)
    options_body(s, 430, 64, 420, 270)
    s.save()


ORDERS_ACTIVE = [
    ('#14', '21:42', 'Nieuw', [('Bier', '2× Hertog Jan', ''), ('Fris', '1× Frisdrank', ' · Cola, Met ijs')], '€ 8,50'),
    ('#12', '21:31', 'In bereiding', [('Snacks', '2× Bitterballen', '')], '€ 11,00'),
]
ORDERS_DONE = [('#9', '20:58', '1× Huiswijn · Rood', 'Geserveerd', '€ 4,00'),
               ('#7', '20:31', "1× Nacho's", 'Geannuleerd', '€ 6,00'),
               ('#4', '19:52', '2× Spa rood', 'Geserveerd', '€ 4,00')]


def order_card(s, x, y, w, o, rows=None):
    num, time, status, lines, total = o
    rows = rows or len(lines)
    h = 167 + 50 * rows
    s.rect(x, y, w, h, STATUS_BG[status], rx=28)
    s.text(x + 18, y + 37, num, 24, 900)
    s.text(x + w - 18, y + 37, f'om {time}', 15, 700, anchor='end')
    progress(s, x + 18, y + 55, w - 36, status)
    for i, (cat, name, opt) in enumerate(lines):
        ly = y + 156 + 48 * i
        thumb(s, x + 18, ly, 38, cat)
        first, last = opt.rsplit(' ', 1) if opt and w < 400 else (opt, '')
        s.rich(x + 68, ly + (16 if last else 25), (name, 16, 800, INK), (first, 14, 700, STRONG))
        s.text(x + 68, ly + 37, last, 14, 700, STRONG)
    s.text(x + w - 18, ly + 26, total, 18, 900, anchor='end')
    return y + h


def status_mark(s, status, cx, cy, h):
    if status == 'Geannuleerd':
        s.icon('x', cx - 12, cy - 12, 24, DANGER, 2.8)
    else:
        s.glass('full', cx, cy, h)


def gen_my_orders():
    s = S('05-mijn-bestellingen-mobiel', 360, 960, 'Mijn bestellingen na het bestellen, mobiel')
    topbar(s)
    h1(s, 'Mijn bestellingen')
    alert(s, 18, 104, 324, ['Bestelling #14 geplaatst'], 'ok', 'check')
    y = order_card(s, 18, 165, 324, ORDERS_ACTIVE[0]) + 12
    y = order_card(s, 18, y, 324, ORDERS_ACTIVE[1]) + 36
    h3(s, 18, y, 'Afgerond')
    for i, (num, time, lines, status, total) in enumerate(ORDERS_DONE):
        ly = y + 18 + i * 58
        status_mark(s, status, 32, ly + 26, 34)
        s.text(57, ly + 22, num, 15, 800)
        s.text(57, ly + 42, time, 14, 600, MUTED)
        s.text(110, ly + 22, lines, 15, 600, MUTED)
        s.text(110, ly + 43, status, 14, 800, DANGER if status == 'Geannuleerd' else MUTED)
        s.text(342, ly + 22, total, 15, 800, anchor='end')
    tabbar(s, GUEST_TABS, 'Bestellingen')
    s.save()
    s = S('05-mijn-bestellingen-desktop', 1280, 800, 'Mijn bestellingen na het bestellen, desktop')
    topnav(s, GUEST_LINKS, 'Mijn bestellingen')
    h1_desktop(s, 'Mijn bestellingen', 'Verjaardag Sanne')
    alert(s, 32, 160, 1216, ['Bestelling #14 geplaatst'], 'ok', 'check')
    order_card(s, 32, 226, 600, ORDERS_ACTIVE[0])
    order_card(s, 648, 226, 600, ORDERS_ACTIVE[1], rows=2)
    h3(s, 32, 540, 'Afgerond', 23)
    xs = [36, 210, 344, 830]
    for x, label in zip(xs, ['Bestelling', 'Tijd', 'Inhoud', 'Status']):
        s.text(x, 582, label, 14, 700, MUTED)
    s.text(1244, 582, 'Totaal', 14, 700, MUTED, 'end')
    for i, (num, time, lines, status, total) in enumerate(ORDERS_DONE):
        y = 626 + i * 54
        s.text(xs[0], y, num, 16, 900)
        s.text(xs[1], y, time)
        s.text(xs[2], y, lines)
        status_mark(s, status, xs[3] + 10, y - 6, 26)
        s.text(xs[3] + 29, y, status, 15, 800, DANGER if status == 'Geannuleerd' else INK)
        s.text(1244, y, total, 16, 800, anchor='end')
    s.save()


def account_body(s, x, y, w):
    s.rect(x, y, w, 136, ACCENT, rx=28)
    avatar(s, x + 64, y + 68, 'sanne', 42, AMBER)
    s.text(x + 124, y + 64, 'sanne', 27, 900)
    s.text(x + 124, y + 90, 'Gast', 17, 600, STRONG)
    s.text(x + 4, y + 183, 'Rol', 17, 600, MUTED)
    s.text(x + w - 4, y + 183, 'Gast', 17, 800, anchor='end')
    s.line(x, y + 207, x + w)
    s.text(x + 4, y + 241, '18+', 17, 600, MUTED)
    s.text(x + w - 4, y + 241, 'Ja, bevestigd door de beheerder', 17 if w > 400 else 16, 800, anchor='end')
    button(s, x, y + 278, w, 'Uitloggen', 'danger', icon='logout')


def gen_account():
    s = S('06-account-mobiel', 360, 760, 'Account, mobiel (gast)')
    topbar(s)
    h1(s, 'Account')
    account_body(s, 18, 107, 324)
    tabbar(s, GUEST_TABS, 'Account')
    s.save()
    s = S('06-account-desktop', 1280, 800, 'Account, desktop (via avatar rechtsboven)')
    topnav(s, GUEST_LINKS, None)
    h1(s, 'Account', None, 360, 130, 36)
    account_body(s, 360, 152, 560)
    s.save()


def gen_no_event():
    s = S('07-geen-event-mobiel', 360, 760, 'Geen event, mobiel (gast)')
    topbar(s, 'sanne')
    cx, y = empty_panel(s, 18, 58, 324, 614, 32)
    for i, l in enumerate(['Er loopt nu geen', 'event']):
        s.text(cx, y + i * 36, l, 32, 900, anchor='middle')
    for i, l in enumerate(['Zodra de bar opengaat, kun je hier', 'bestellen. Deze pagina ververst', 'vanzelf.']):
        s.text(cx, y + 78 + i * 25, l, 16, 600, anchor='middle')
    tabbar(s, GUEST_TABS, 'Menu')
    s.save()
    s = S('07-geen-event-desktop', 1280, 800, 'Geen event, desktop (gast)')
    topnav(s, GUEST_LINKS, 'Menu', event='Geen event')
    cx, y = empty_panel(s, 32, 78, 1216, 682, 44)
    s.text(cx, y, 'Er loopt nu geen event', 44, 900, anchor='middle')
    s.text(cx, y + 50, 'Zodra de bar opengaat, kun je hier bestellen. Deze pagina ververst vanzelf.', 18, 600, anchor='middle')
    s.save()


# ---------- schermen: medewerker en beheerder ----------

BITTER, HJ = ('Snacks', '2× Bitterballen', ''), ('Bier', '2× Hertog Jan', '')
BOARD = {
    'Nieuw': [('#14', 'pieter', '12 min geleden', [HJ, ('Fris', '1× Frisdrank', ' Cola, Met ijs'), BITTER]),
              ('#15', 'sanne', '2 min geleden', [('Wijn', '1× Huiswijn', ' Rood')]), ('#16', 'jeroen', 'zojuist', [BITTER])],
    'In bereiding': [('#12', 'sanne', '9 min geleden', [BITTER]), ('#13', 'anouk', '6 min geleden', [('Snacks', "1× Nacho's", '')])],
    'Geserveerd': [('#11', 'tim', 'om 21:38', [('Fris', '2× Spa rood', '')]), ('#10', 'pieter', 'om 21:30', [('Bier', '1× Speciaalbier', ' Tripel')]),
                   ('#9', 'sanne', 'om 21:12', [('Wijn', '1× Huiswijn', ' Rood')]), ('#8', 'tim', 'om 21:05', [HJ])],
}
COUNTS = {'Nieuw': 3, 'In bereiding': 2, 'Geserveerd': 18}


def board_card(s, x, y, w, c):
    num, guest, ago, lines = c
    h = 62 + 52 * len(lines)
    s.rect(x, y, w, h, WHITE, rx=22)
    s.rich(x + 16, y + 34, (num, 20, 900, INK), (' ' + guest, 20, 600, INK))
    badge(s, x + w - 16, y + 27, ago, 'ink' if ago == '12 min geleden' else 'neutral', 'end', 'clock')
    for i, (cat, name, opt) in enumerate(lines):
        ly = y + 52 + i * 52
        thumb(s, x + 16, ly, 44, cat)
        s.rich(x + 72, ly + 27, (name, 16, 800, INK), (opt, 14, 700, STRONG))
    return y + h + 10


def board_desktop(s, empty_new=False):
    topnav(s, ADMIN_LINKS, 'Bestellingen', 'rocco')
    h1_desktop(s, 'Bestellingen', 'Verjaardag Sanne · 23 bestellingen · ververst automatisch')
    button(s, 995, 83, 253, 'Bestellen namens gast', 'amber', icon='plus', size=16)
    for i, (status, cards) in enumerate(BOARD.items()):
        x, w = 32 + i * 410.5, 395
        empty = empty_new and status == 'Nieuw'
        s.rect(x, 160, w, 700, STATUS_BG[status], rx=28)
        s.glass(LEVEL[status], x + 38, 200, 44)
        s.text(x + 67, 206, status, 21, 900)
        s.text(x + w - 20, 206, str(0 if empty else COUNTS[status]), 21, 900, anchor='end')
        if empty:
            s.glass('empty', x + w / 2, 530, 110)
            s.text(x + w / 2, 621, 'Geen nieuwe bestellingen. Nieuwe', 17, 800, anchor='middle')
            s.text(x + w / 2, 647, 'bestellingen verschijnen hier vanzelf.', 17, 800, anchor='middle')
            continue
        y = 236
        for c in cards:
            y = board_card(s, x + 14, y, w - 28, c)


def gen_board():
    s = S('08-bord-mobiel', 360, 760, 'Bestellingenbord, mobiel (beheerder)')
    topbar(s)
    h1(s, 'Bestellingen')
    for (status, n), x, w in zip(COUNTS.items(), [12, 143, 248], [125, 99, 100]):
        on = status == 'Nieuw'
        s.rect(x, 107, w, 104 if on else 84, STATUS_BG[status] if on else SUNKEN, rx=24)
        s.glass(LEVEL[status], x + w / 2, 139, 32)
        s.text(x + w / 2, 173, f'{status} {n}', 13 if on else 12.5, 800, anchor='middle')
    s.rect(12, 191, 336, 600, STATUS_BG['Nieuw'], rx=24)
    s.rect(12, 180, 80, 60, STATUS_BG['Nieuw'])
    y = 203
    for c in BOARD['Nieuw']:
        y = board_card(s, 24, y, 312, c)
    tabbar(s, STAFF_TABS, 'Bestellingen')
    s.save()
    s = S('08-bord-desktop', 1280, 800, 'Bestellingenbord, desktop (beheerder)')
    board_desktop(s)
    s.save()
    s = S('08-bord-desktop-leeg', 1280, 800, 'Bestellingenbord met lege kolom, desktop')
    board_desktop(s, empty_new=True)
    s.save()


DETAIL_LINES = [('Bier', '2× Hertog Jan', None, '€ 6,00'), ('Fris', '1× Frisdrank', 'Cola, Met ijs', '€ 2,50'),
                ('Snacks', '2× Bitterballen', None, '€ 11,00')]


def detail_body(s, x, y, w):
    s.rect(x, y, w, 214, STATUS_BG['Nieuw'], rx=28)
    s.rich(x + 20, y + 47, ('#14', 32, 900, INK), (' pieter', 32, 600, INK))
    bw = badge(s, x + 20, y + 80, '12 min geleden', 'ink', icon='clock')
    s.text(x + 30 + bw, y + 85, 'om 21:32', 16, 600)
    progress(s, x + 20, y + 107, w - 40, 'Nieuw')
    s.icon('user', x, y + 228, 20, MUTED, 2)
    s.text(x + 28, y + 243, 'Geplaatst door rocco namens pieter', 15, 600, MUTED)
    y += 272
    for cat, name, opt, price in DETAIL_LINES:
        thumb(s, x, y, 62, cat)
        s.text(x + 76, y + (26 if opt else 37), name, 17, 800)
        if opt:
            s.text(x + 76, y + 48, opt, 15, 600, MUTED)
        s.text(x + w, y + 37, price, 17, 800, anchor='end')
        y += 82
    s.line(x, y + 1, x + w)
    s.text(x, y + 38, 'Totaal', 18, 800)
    s.text(x + w, y + 39, '€ 19,50', 24, 900, anchor='end')
    s.text(x, y + 81, 'Volgende stap', 19, 900)
    button(s, x, y + 94, w, 'Start bereiding', 'amber')
    button(s, x, y + 158, w, 'Annuleer bestelling', 'danger')
    return y + 212


def gen_detail():
    s = S('09-bestelling-detail-mobiel', 360, 940, 'Bestellingdetail, mobiel (beheerder)')
    topbar(s)
    back_link(s, 'Bestellingen')
    detail_body(s, 18, 116, 324)
    tabbar(s, STAFF_TABS, 'Bestellingen')
    s.save()
    s = S('09-bestelling-detail-desktop', 1280, 800, 'Bestellingdetail als paneel, desktop')
    board_desktop(s)
    scrim(s)
    s.rect(840, 0, 480, 800, WHITE, rx=32)
    end = detail_body(s, 862, 24, 396)
    close(s, 1216, 62)
    s.text(862, end + 24, 'Annuleren vraagt eerst om bevestiging.', 14, 600, MUTED)
    s.save()


GUESTS = [('anouk', True), ('daan', False), ('jeroen', True), ('pieter', True), ('sanne', True), ('tim', False)]


def person_row(s, x, y, w, name, adult, sub=None, selected=False, label=None):
    if selected:
        s.rect(x, y, w, 66 if sub else 62, ACCENT, rx=22)
    avatar(s, x + 36, y + 32, name, fill=AMBER if selected else ACCENT)
    s.text(x + 72, y + (27 if sub else 38), label or name, 17, 800)
    if sub:
        s.text(x + 72, y + 49, sub, 15, 600, STRONG if selected else MUTED)
    kind = 'danger' if not adult else 'white' if selected else 'neutral'
    badge(s, x + w - 50, y + 32, '18+' if adult else 'Onder 18', kind, 'end')
    chevron(s, x + w - 36, y + 32)


def gen_on_behalf():
    s = S('10-bestellen-namens-mobiel', 360, 760, 'Bestellen namens gast: gast kiezen, mobiel')
    topbar(s)
    h1(s, 'Bestellen namens', 'Kies eerst de gast, daarna zie je het menu.')
    search(s, 18, 131, 324, 'Zoek gast')
    for i, (g, adult) in enumerate(GUESTS):
        person_row(s, 18, 197 + i * 66, 324, g, adult)
    tabbar(s, STAFF_TABS, 'Bestellen')
    s.save()
    s = S('10-bestellen-namens-desktop', 1280, 800, 'Bestellen namens gast, desktop')
    topnav(s, ADMIN_LINKS, 'Bestellen', 'rocco')
    h1_desktop(s, 'Bestellen namens', 'Kies eerst de gast, daarna zie je het menu.')
    search(s, 32, 151, 400, 'Zoek gast')
    for i, (g, adult) in enumerate(GUESTS):
        person_row(s, 32, 217 + i * 66, 400, g, adult, selected=g == 'sanne')
    s.rect(465, 78, 783, 60, INK, rx=22)
    avatar(s, 497, 108, 'sanne', 20, AMBER)
    s.text(528, 114, 'Je bestelt namens sanne (18+)', 17, 800, WHITE)
    chips(s, 465, 151)
    menu_grid(s, 465, 233, 385.5, {'Frisdrank': 1})
    s.rect(465, 726, 783, 80, WHITE)
    cart_bar(s, 465, 736, 783, 1, 'Winkelwagen · sanne', '€ 2,50')
    s.save()


STOCK = [('Hertog Jan', 'fles', '24'), ('Tripel', 'fles', '4'), ('IPA', 'fles', '11'), ('Witbier', 'fles', '9'),
         ('Huiswijn rood', 'ml', '2.250'), ('Cola', 'blik', '3'), ('Bitterballen', 'stuk', '64'), ("Nacho's", 'portie', '6')]


def stock_rows(s, x, y, w, selected=None):
    for i, (name, unit, n) in enumerate(STOCK):
        ry, low = y + i * 62, n in '43'
        if name == selected:
            s.rect(x, ry, w, 60, ACCENT, rx=22)
        s.rich(x + 14, ry + 36, (name, 17, 800, INK), (' ' + unit, 15, 600, STRONG if name == selected else MUTED))
        s.text(x + w - 46, ry + 37, n, 19, 900, DANGER if low else INK, 'end')
        if low:
            badge(s, x + w - 88, ry + 30, 'Bijna op', 'low' if name == selected else 'danger', 'end')
        chevron(s, x + w - 36, ry + 30)


def gen_stock():
    s = S('11-voorraad-mobiel', 360, 760, 'Voorraad, mobiel (beheerder)')
    topbar(s)
    h1(s, 'Voorraad', '8 voorraaditems · 2 bijna op')
    button(s, 232, 63, 110, 'Nieuw', h=50, icon='plus', size=16)
    search(s, 18, 131, 324, 'Zoek voorraaditem')
    stock_rows(s, 18, 197, 324)
    tabbar(s, STAFF_TABS, 'Voorraad')
    s.save()
    s = S('11-voorraad-desktop', 1280, 800, 'Voorraad met correctie en mutatielog, desktop (beheerder)')
    topnav(s, ADMIN_LINKS, 'Voorraad', 'rocco')
    h1_desktop(s, 'Voorraad', '8 voorraaditems · 2 bijna op')
    button(s, 1024, 85, 224, 'Nieuw voorraaditem', h=50, icon='plus', size=16)
    search(s, 32, 160, 592, 'Zoek voorraaditem')
    stock_rows(s, 32, 226, 592, 'Tripel')
    s.rect(656, 160, 592, 382, ACCENT, rx=28)
    s.text(678, 204, 'Tripel', 27, 900)
    s.text(678, 228, 'Eenheid: fles', 15, 600, STRONG)
    badge(s, 678, 252, 'Bijna op', 'low')
    s.text(1226, 240, '4', 56, 900, anchor='end')
    s.text(678, 299, 'Correctie', 19, 900)
    field(s, 678, 332, 214, 'Aantal', '+24')
    field(s, 904, 332, 322, 'Reden', 'Krat gehaald')
    x = 678
    for label in ['Aangevuld', 'Kapot', 'Weggegooid', 'Telling']:
        x += small_button(s, x, 409, label, 'white') + 8
    button(s, 678, 467, 548, 'Correctie opslaan')
    s.text(656, 584, 'Mutatielog', 19, 900)
    for i, (d, r, who) in enumerate([('−2', 'Gebroken flessen', 'rocco · 23 dec, 20:45'), ('+12', 'Startvoorraad', 'rocco · 23 dec, 19:30'),
                                     ('−6', 'Telling na vorig event', 'rocco · 14 sep, 16:00')]):
        y = 604 + i * 45
        s.line(656, y, 1248)
        s.text(656, y + 28, d, 16, 900)
        s.text(708, y + 28, r)
        s.text(1248, y + 28, who, 14, 600, MUTED, 'end')
    s.text(656, 777, 'Wijzigen', 19, 900)
    s.save()


PRODUCT_LIST = [('Bier', [('Hertog Jan', '€ 3,00', True), ('Speciaalbier', '€ 4,50', True)]),
                ('Fris', [('Frisdrank', '€ 2,50', False), ('Spa rood', '€ 2,00', False)]),
                ('Snacks', [('Bitterballen', '€ 5,50', False), ("Nacho's", '€ 6,00', False)])]


def product_list(s, x, y, w, selected=None):
    for cat, products in PRODUCT_LIST:
        lw = tw(cat, 16, 800) + 28
        s.rect(x, y, lw, 30, TINT[cat], rx=15)
        s.text(x + lw / 2, y + 20.5, cat, 16, 800, anchor='middle')
        for i, (name, price, adult) in enumerate(products):
            ry = y + 36 + i * 70
            if name == selected:
                s.rect(x, ry, w, 66, TINT[cat], rx=22)
            thumb(s, x + 8, ry + 7, 52, cat)
            s.text(x + 74, ry + 29, name, 17, 800)
            s.text(x + 74, ry + 51, price, 15, 600, STRONG if name == selected else MUTED)
            if adult:
                badge(s, x + w - 46, ry + 33, '18+', anchor='end')
            chevron(s, x + w - 33, ry + 33)
        y += 196


def photo_field(s, x, y, w, cat):
    s.text(x, y, 'Foto', 14, 800)
    s.rect(x, y + 11, w, 140, SUNKEN, rx=22)
    s.drink(CAT_DRINK[cat], x + 58, y + 81, 92)
    s.text(x + 112, y + 46, 'Nog geen foto. Gasten', 15)
    s.text(x + 112, y + 67, 'zien dan deze tekening.', 15)
    button(s, x + 112, y + 83, 166, 'Kies een foto', h=48, icon='camera', size=16)
    s.text(x, y + 174, 'Jpg, png of webp, hooguit 2 MB.', 14, 600, MUTED)
    return y + 211


def product_fields(s, x, y, w, cat, name, text, price):
    y = photo_field(s, x, y, w, cat)
    y = field(s, x, y, w, 'Naam', name) + 30
    y = field(s, x, y, w, 'Beschrijving', text, h=100) + 30
    left = w * 0.56
    field(s, x, y, left, 'Categorie', cat)
    y = field(s, x + left + 12, y, w - left - 12, 'Prijs (€)', price) + 21
    switch(s, x, y, 'Alleen 18+', x + w)
    switch(s, x, y + 48, 'Verborgen op het menu', x + w)
    return y + 122


def gen_products():
    s = S('12-producten-mobiel', 360, 760, 'Producten, mobiel (beheerder)')
    topbar(s)
    h1(s, 'Producten', '8 producten · 1 verborgen')
    button(s, 232, 63, 110, 'Nieuw', h=50, icon='plus', size=16)
    search(s, 18, 131, 324, 'Zoek product')
    product_list(s, 18, 201, 324)
    tabbar(s, STAFF_TABS, 'Meer')
    s.save()

    s = S('12-producten-desktop', 1280, 800, 'Producten met formulier, desktop (beheerder)')
    topnav(s, ADMIN_LINKS, 'Producten', 'rocco')
    h1_desktop(s, 'Producten', '8 producten · 1 verborgen')
    button(s, 1066, 85, 182, 'Nieuw product', h=50, icon='plus', size=16)
    search(s, 32, 160, 592, 'Zoek product')
    product_list(s, 32, 230, 592, 'Frisdrank')
    s.text(656, 185, 'Frisdrank', 27, 900)
    product_fields(s, 656, 224, 592, 'Fris', 'Frisdrank', 'Koud uit de koelkast', '2,50')
    s.save()

    s = S('13-product-formulier-mobiel', 360, 1290, 'Productformulier, mobiel (beheerder)')
    topbar(s)
    back_link(s, 'Producten')
    h1(s, 'Bitterballen', y=138)
    y = product_fields(s, 18, 176, 324, 'Snacks', 'Bitterballen', '8 stuks, met mosterd', '5,50')
    s.text(18, y, 'Voorraadverbruik', 19, 900)
    s.rect(19, y + 15, 176, 46, WHITE, rx=16, stroke=CONTROL)
    s.text(34, y + 44, 'Bitterballen', 16)
    s.add(f'<path d="M172 {y + 36:.0f}l5 5 5-5" fill="none" stroke="{INK}" stroke-width="2"/>')
    s.rect(205, y + 15, 56, 46, WHITE, rx=16, stroke=CONTROL)
    s.text(233, y + 44, '8', 16, anchor='middle')
    s.text(270, y + 43, 'stuk', 15)
    s.icon('trash', 312, y + 27, 22, DANGER)
    small_button(s, 18, y + 72, 'Voorraaditem', icon='plus')
    y += 150
    s.text(18, y, 'Optiegroepen', 19, 900)
    s.text(18, y + 22, 'De gast kiest één optie per groep.', 14, 600, MUTED)
    small_button(s, 18, y + 38, 'Groep', icon='plus')
    button(s, 18, y + 100, 324, 'Opslaan')
    button(s, 18, y + 168, 324, 'Product verwijderen', 'danger', icon='trash')
    tabbar(s, STAFF_TABS, 'Meer')
    s.save()


PAST_EVENTS = [('BBQ buren', '14 sep 2026, 16:00', '7 u 40 min'), ('Housewarming', '3 mei 2026, 20:00', '6 u 10 min'),
               ('Oud en nieuw', '31 dec 2025, 21:00', '6 u'), ('Kerstborrel', '20 dec 2025, 19:00', '6 u 15 min')]


def past_events(s, x, y, w):
    for i, (name, date, length) in enumerate(PAST_EVENTS):
        ry = y + i * 75
        s.glass('full', x + 18, ry + 37, 36)
        s.text(x + 45, ry + 31, name, 17, 800)
        s.text(x + 45, ry + 53, date, 15, 600, MUTED)
        s.text(x + w - 4, ry + 42, length, 15, 700, anchor='end')
        s.line(x, ry + 75, x + w)


def gen_events():
    s = S('14-events-mobiel', 360, 760, 'Events met lopend event, mobiel (beheerder)')
    topbar(s)
    h1(s, 'Events', 'Er kan maar één event tegelijk lopen.')
    s.rect(18, 131, 324, 262, ACCENT, rx=28)
    badge(s, 40, 166, 'Loopt', 'ink')
    s.text(40, 209, 'Verjaardag', 27, 900)
    s.text(40, 241, 'Sanne', 27, 900)
    s.text(40, 270, 'Gestart om 19:30', 15, 600, STRONG)
    s.text(40, 292, '· 23 bestellingen', 15, 600, STRONG)
    s.glass('half', 278, 250, 110)
    button(s, 40, 317, 280, 'Event stoppen', 'danger')
    h3(s, 18, 444, 'Eerdere events')
    past_events(s, 18, 456, 324)
    tabbar(s, STAFF_TABS, 'Meer')
    s.save()
    s = S('14-events-desktop', 1280, 800, 'Events zonder lopend event: starten, desktop (beheerder)')
    topnav(s, ADMIN_LINKS, 'Events', 'rocco', 'Geen event')
    h1_desktop(s, 'Events', 'Er kan maar één event tegelijk lopen.')
    alert(s, 32, 160, 1216, ['Er loopt nu geen event. Gasten kunnen niet bestellen.'], 'warn')
    s.rect(32, 225, 592, 334, PANEL, rx=28)
    s.text(54, 268, 'Nieuw event starten', 23, 900)
    field(s, 54, 306, 548, 'Naam', 'Kerstborrel 2026')
    s.text(54, 402, 'Voorraad', 14, 800)
    segmented(s, 54, 414, 548, ['Voorraad meenemen', 'Voorraad op 0 zetten'])
    button(s, 54, 482, 548, 'Event starten', icon='calendar')
    h3(s, 656, 244, 'Eerdere events')
    past_events(s, 656, 254, 592)
    s.save()


USERS = [('rocco', 'Beheerder', True), ('lisa', 'Medewerker', True), ('anouk', 'Gast', True), ('daan', 'Gast', False),
         ('jeroen', 'Gast', True), ('pieter', 'Gast', True), ('sanne', 'Gast', True), ('tim', 'Gast', False)]


def user_rows(s, x, y, w, selected=None):
    for i, (name, role, adult) in enumerate(USERS):
        person_row(s, x, y + i * 68, w, name, adult, role, name == selected, 'rocco (jij)' if name == 'rocco' else None)


def gen_users():
    s = S('15-gebruikers-mobiel', 360, 760, 'Gebruikers, mobiel (beheerder)')
    topbar(s)
    h1(s, 'Gebruikers', '8 gebruikers')
    button(s, 232, 63, 110, 'Nieuw', h=50, icon='plus', size=16)
    search(s, 18, 131, 324, 'Zoek gebruiker')
    user_rows(s, 18, 197, 324)
    tabbar(s, STAFF_TABS, 'Meer')
    s.save()
    s = S('15-gebruikers-desktop', 1280, 800, 'Gebruikers met formulier, desktop (beheerder)')
    topnav(s, ADMIN_LINKS, 'Gebruikers', 'rocco')
    h1_desktop(s, 'Gebruikers', '8 gebruikers')
    button(s, 1044, 85, 204, 'Nieuwe gebruiker', h=50, icon='plus', size=16)
    search(s, 32, 160, 592, 'Zoek gebruiker')
    user_rows(s, 32, 226, 592, 'sanne')
    avatar(s, 686, 190, 'sanne', 30, AMBER)
    s.text(730, 199, 'Gebruiker wijzigen', 27, 900)
    field(s, 656, 254, 592, 'Gebruikersnaam', 'sanne')
    s.text(656, 349, 'Rol', 14, 800)
    segmented(s, 656, 361, 592, ['Gast', 'Medewerker', 'Beheerder'])
    switch(s, 656, 433, '18 jaar of ouder', 1248, True, 'Bepaalt of sanne 18+-producten kan bestellen.')
    button(s, 656, 492, 592, 'Opslaan')
    s.line(656, 566, 1248)
    field(s, 656, 601, 592, 'Nieuw wachtwoord', right_icon='eye')
    button(s, 656, 678, 592, 'Wachtwoord instellen', 'secondary')
    s.line(656, 752, 1248)
    s.save()


def gen_more():
    s = S('16-meer-mobiel', 360, 760, 'Meer, mobiel (beheerder)')
    topbar(s)
    h1(s, 'Meer')
    y = 128
    for title, rows in [('Beheer', [('tag', 'Producten'), ('calendar', 'Events'), ('users', 'Gebruikers')]),
                        ('Account', [('user', 'Account'), ('logout', 'Uitloggen')])]:
        h3(s, 18, y, title)
        y += 20
        for ic, label in rows:
            out = label == 'Uitloggen'
            fg = DANGER if out else INK
            s.rect(18, y, 324, 76, DANGER_BG if out else SUNKEN, rx=22)
            s.rect(32, y + 14, 48, 48, WHITE, rx=16)
            s.icon(ic, 44, y + 26, 24, fg)
            s.text(94, y + 44, label, 17, 800, fg)
            if label == 'Account':
                s.text(292, y + 43, 'rocco', 15, 700, anchor='end')
            s.icon('chevron-right', 305, y + 27, 22, fg)
            y += 86
        y += 23
    tabbar(s, STAFF_TABS, 'Meer')
    s.save()


if __name__ == '__main__':
    for gen in (gen_login, gen_menu, gen_cart, gen_options, gen_my_orders, gen_account, gen_no_event, gen_board,
                gen_detail, gen_on_behalf, gen_stock, gen_products, gen_events, gen_users, gen_more):
        gen()
