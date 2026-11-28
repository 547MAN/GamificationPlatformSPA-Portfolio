import type { MouseEvent } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'

interface BackLinkProps {
  // Used when there is no earlier page in the app, such as after opening a link directly.
  fallback: string
  className?: string
}

// "Back" returns to the page the user came from, as in Subapp 1.
const BackLink = ({ fallback, className }: BackLinkProps) => {
  const navigate = useNavigate()
  const location = useLocation()

  const handleClick = (event: MouseEvent<HTMLAnchorElement>) => {
    if (location.key !== 'default') {
      event.preventDefault()
      navigate(-1)
    }
  }

  return (
    <Link to={fallback} className={className} onClick={handleClick}>
      Back
    </Link>
  )
}

export default BackLink
