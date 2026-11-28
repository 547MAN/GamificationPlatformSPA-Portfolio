import { useEffect } from 'react'

// Sets the browser tab title in the format:
// "<page title> - Learning Challenge Hub". Screen readers announce it when a page opens.
const usePageTitle = (title: string | null | undefined) => {
  useEffect(() => {
    if (title) document.title = `${title} - Learning Challenge Hub`
  }, [title])
}

export default usePageTitle
