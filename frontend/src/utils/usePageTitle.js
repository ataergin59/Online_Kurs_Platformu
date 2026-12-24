import { useEffect } from 'react'

const SITE = 'Online Kurs'

/** Tarayıcı sekmesinin başlığını ayarlar. Başlık henüz bilinmiyorsa site adı görünür. */
export function usePageTitle(title) {
  useEffect(() => { document.title = title ? `${title} | ${SITE}` : SITE }, [title])
}
